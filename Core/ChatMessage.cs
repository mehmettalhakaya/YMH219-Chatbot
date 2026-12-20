using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Chatbot.Core
{
    public sealed class ChatMessage
    {
        public string Role { get; private set; }
        public string Content { get; private set; }
        public ChatMessage(string role, string content)
        {
            if (role != "system" && role != "user" && role != "assistant") throw new ArgumentException("Geçersiz mesaj rolü.");
            if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Mesaj boş olamaz.");
            if (content.Length > 12000) throw new ArgumentException("Bir mesaj en fazla 12000 karakter olabilir.");
            Role = role; Content = content;
        }
    }
    public sealed class ChatReply
    {
        public string Content { get; private set; }
        public bool Truncated { get; private set; }
        public ChatReply(string content, bool truncated = false)
        {
            if (string.IsNullOrWhiteSpace(content) || content.Length > 12000) throw new ArgumentException("Model yanıtı boş veya fazla uzun.");
            Content = content; Truncated = truncated;
        }
    }
    public interface IChatService : IDisposable
    {
        Task<IReadOnlyList<string>> ListModelsAsync(CancellationToken token);
        Task<ChatReply> SendAsync(string model, IReadOnlyList<ChatMessage> messages, CancellationToken token);
    }
    public sealed class ChatServiceException : Exception
    {
        public ChatServiceException(string message, Exception inner = null) : base(message, inner) { }
    }
}
