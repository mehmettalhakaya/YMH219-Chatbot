using System;
using System.Collections.Generic;
using System.Linq;

namespace Chatbot.Core
{
    // Yalnız tamamlanan kullanıcı/asistan çiftleri kalıcı oturum geçmişine eklenir.
    public sealed class Conversation
    {
        public const int MaximumTurns = 12;
        public const int MaximumInputLength = 2000;
        public const int MaximumContextCharacters = 14000;
        public const string DefaultPrompt = "Sen yardımcı bir Türkçe sohbet asistanısın. Kısa, anlaşılır ve doğru yanıt ver. Emin olmadığında bunu belirt. Önceki mesajların bağlamını dikkate al.";
        private readonly List<ChatMessage> history = new List<ChatMessage>();
        public string Model { get; private set; }
        public string SystemPrompt { get; private set; }
        public IReadOnlyList<ChatMessage> Messages { get { return Array.AsReadOnly(history.ToArray()); } }

        public Conversation(string model, string prompt)
        {
            if (string.IsNullOrWhiteSpace(model) || model.Length > 200 || model.Any(char.IsWhiteSpace)) throw new ArgumentException("Geçerli bir yerel model seçin.");
            if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > 1000) throw new ArgumentException("Sistem talimatı 1–1000 karakter olmalıdır.");
            Model = model; SystemPrompt = prompt.Trim();
        }
        public IReadOnlyList<ChatMessage> Prepare(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Göndermek için bir mesaj yazın.");
            text = text.Trim();
            if (text.Length > MaximumInputLength) throw new ArgumentException("Mesaj en fazla 2000 karakter olabilir.");
            var request = new List<ChatMessage> { new ChatMessage("system", SystemPrompt) };
            request.AddRange(history);
            request.Add(new ChatMessage("user", text));
            while (request.Count > 2 && request.Sum(m => m.Content.Length) > MaximumContextCharacters) request.RemoveRange(1, 2);
            return request.AsReadOnly();
        }
        public void Complete(string text, ChatReply reply)
        {
            var prepared = Prepare(text);
            if (reply == null) throw new ArgumentNullException(nameof(reply));
            history.Add(prepared[prepared.Count - 1]);
            history.Add(new ChatMessage("assistant", reply.Content));
            while (history.Count > MaximumTurns * 2 || history.Sum(m => m.Content.Length) + SystemPrompt.Length > MaximumContextCharacters)
                history.RemoveRange(0, 2);
        }
    }
}
