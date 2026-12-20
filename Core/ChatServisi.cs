using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Chatbot.Core
{
    public sealed class ChatServisi : IChatService
    {
        public const string Endpoint = "http://127.0.0.1:11434/";
        private readonly HttpClient client;
        private readonly TimeSpan timeout;
        private bool disposed;
        public ChatServisi() : this(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false }, TimeSpan.FromSeconds(120)) { }
        public ChatServisi(HttpMessageHandler handler, TimeSpan timeout)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
            this.timeout = timeout;
            client = new HttpClient(handler, true) { BaseAddress = new Uri(Endpoint), Timeout = Timeout.InfiniteTimeSpan };
        }
        public async Task<IReadOnlyList<string>> ListModelsAsync(CancellationToken token)
        {
            string json = await RequestAsync(HttpMethod.Get, "api/tags", null, token).ConfigureAwait(false);
            try
            {
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement root = document.RootElement;
                    if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("models", out JsonElement models) || models.ValueKind != JsonValueKind.Array)
                        throw new ChatServiceException("Ollama model listesi okunamadı.");
                    var names = new List<string>();
                    foreach (JsonElement model in models.EnumerateArray())
                    {
                        if (model.ValueKind != JsonValueKind.Object) continue;
                        if (model.TryGetProperty("remote_host", out _) || model.TryGetProperty("remote_model", out _)) continue;
                        if (model.TryGetProperty("name", out JsonElement name) && name.ValueKind == JsonValueKind.String && IsLocalModel(name.GetString()))
                            names.Add(name.GetString());
                    }
                    return Array.AsReadOnly(names.Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Take(100).ToArray());
                }
            }
            catch (JsonException error) { throw new ChatServiceException("Ollama model listesinde geçersiz JSON var.", error); }
        }
        public async Task<ChatReply> SendAsync(string model, IReadOnlyList<ChatMessage> messages, CancellationToken token)
        {
            if (!IsLocalModel(model)) throw new ArgumentException("Yerel bir model seçin; bulut modelleri desteklenmiyor.");
            if (messages == null || messages.Count < 2 || messages.Count > 26 || messages[0]?.Role != "system" || messages[messages.Count - 1]?.Role != "user")
                throw new ArgumentException("Geçerli konuşma geçmişi gerekli.");
            for (int i = 1; i < messages.Count; i++)
                if (messages[i] == null || messages[i].Role != (i % 2 == 1 ? "user" : "assistant")) throw new ArgumentException("Mesaj sırası geçersiz.");
            string payload = JsonSerializer.Serialize(new
            {
                model,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
                stream = false,
                think = false,
                options = new { temperature = 0.4, num_ctx = 8192, num_predict = 512 }
            });
            string json = await RequestAsync(HttpMethod.Post, "api/chat", payload, token).ConfigureAwait(false);
            try
            {
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement root = document.RootElement;
                    if (root.ValueKind != JsonValueKind.Object) throw new ChatServiceException("Ollama yanıt biçimi geçersiz.");
                    if (root.TryGetProperty("error", out _)) throw new ChatServiceException("Ollama isteği tamamlayamadı. Modeli ve sunucu durumunu kontrol edin.");
                    if (!root.TryGetProperty("done", out JsonElement done) || done.ValueKind != JsonValueKind.True ||
                        !root.TryGetProperty("message", out JsonElement message) || message.ValueKind != JsonValueKind.Object ||
                        !message.TryGetProperty("role", out JsonElement role) || role.ValueKind != JsonValueKind.String || role.GetString() != "assistant" ||
                        !message.TryGetProperty("content", out JsonElement content) || content.ValueKind != JsonValueKind.String ||
                        string.IsNullOrWhiteSpace(content.GetString()) || content.GetString().Length > 12000)
                        throw new ChatServiceException("Ollama geçerli ve tamamlanmış bir bot yanıtı döndürmedi.");
                    bool truncated = root.TryGetProperty("done_reason", out JsonElement reason) && reason.ValueKind == JsonValueKind.String && reason.GetString() == "length";
                    return new ChatReply(content.GetString(), truncated);
                }
            }
            catch (JsonException error) { throw new ChatServiceException("Ollama geçersiz JSON yanıtı döndürdü.", error); }
        }
        public static bool IsLocalModel(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length <= 200 && !name.Any(char.IsWhiteSpace) &&
                name.IndexOf("cloud", StringComparison.OrdinalIgnoreCase) < 0 && !name.Contains("://");
        }
        private async Task<string> RequestAsync(HttpMethod method, string path, string json, CancellationToken token)
        {
            if (disposed) throw new ObjectDisposedException(nameof(ChatServisi));
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(token))
            using (var request = new HttpRequestMessage(method, path))
            {
                deadline.CancelAfter(timeout);
                if (json != null) request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    using (var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token).ConfigureAwait(false))
                    {
                        if ((int)response.StatusCode == 404) throw new ChatServiceException("Seçilen model bulunamadı. Model listesini yenileyin veya Ollama ile modeli indirin.");
                        if (!response.IsSuccessStatusCode) throw new ChatServiceException("Ollama isteği tamamlayamadı (HTTP " + (int)response.StatusCode + "). Modeli veya kullanılabilir belleği kontrol edin.");
                        if (response.Content == null) throw new ChatServiceException("Ollama boş yanıt döndürdü.");
                        const int maximum = 1048576;
                        if (response.Content.Headers.ContentLength > maximum) throw new ChatServiceException("Ollama yanıtı boyut sınırını aşıyor.");
                        using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                        using (var memory = new MemoryStream())
                        {
                            var buffer = new byte[4096]; int read;
                            while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, deadline.Token).ConfigureAwait(false)) > 0)
                            {
                                if (memory.Length + read > maximum) throw new ChatServiceException("Ollama yanıtı boyut sınırını aşıyor.");
                                memory.Write(buffer, 0, read);
                            }
                            deadline.Token.ThrowIfCancellationRequested();
                            return Encoding.UTF8.GetString(memory.ToArray());
                        }
                    }
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested)
                { throw new ChatServiceException("Model yanıtı zaman aşımına uğradı. Daha küçük bir model deneyin."); }
                catch (HttpRequestException error)
                { throw new ChatServiceException("Ollama'ya bağlanılamadı. Ollama'yı başlatıp Modelleri Yenile'ye basın.", error); }
                catch (IOException error)
                { throw new ChatServiceException("Ollama bağlantısı yanıt alınırken kesildi. Tekrar deneyin.", error); }
            }
        }
        public void Dispose() { if (disposed) return; disposed = true; client.Dispose(); }
    }
}
