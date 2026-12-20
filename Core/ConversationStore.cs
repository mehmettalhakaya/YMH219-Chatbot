using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Chatbot.Core
{
    public static class ConversationStore
    {
        public static void Save(string path, Conversation conversation)
        {
            if (conversation == null) throw new ArgumentNullException(nameof(conversation));
            string json = JsonSerializer.Serialize(new { version = 1, model = conversation.Model, systemPrompt = conversation.SystemPrompt,
                messages = conversation.Messages.Select(m => new { role = m.Role, content = m.Content }).ToArray() }, new JsonSerializerOptions { WriteIndented = true });
            string full = Path.GetFullPath(path);
            string temporary = Path.Combine(Path.GetDirectoryName(full), "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(temporary, json, new UTF8Encoding(false));
                if (File.Exists(full)) File.Replace(temporary, full, null); else File.Move(temporary, full);
            }
            finally
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
        public static Conversation Load(string path)
        {
            try
            {
                string json;
                using (var stream = File.OpenRead(path))
                {
                    if (stream.Length > 524288) throw new InvalidDataException("Sohbet dosyası en fazla 512 KiB olabilir.");
                    using (var reader = new StreamReader(stream, new UTF8Encoding(false,true), true)) json = reader.ReadToEnd();
                }
                using (JsonDocument document = JsonDocument.Parse(json,new JsonDocumentOptions { MaxDepth = 8 }))
                {
                    JsonElement root=document.RootElement;
                    if (root.ValueKind!=JsonValueKind.Object || !root.TryGetProperty("version",out JsonElement version) || !version.TryGetInt32(out int number) || number!=1)
                        throw new InvalidDataException("Desteklenmeyen sohbet dosyası sürümü.");
                    string model=ReadString(root,"model"), prompt=ReadString(root,"systemPrompt");
                    if (!ChatServisi.IsLocalModel(model)) throw new InvalidDataException("Sohbet dosyasında yerel model gerekli.");
                    var conversation=new Conversation(model,prompt);
                    if(!root.TryGetProperty("messages",out JsonElement messages) || messages.ValueKind!=JsonValueKind.Array || messages.GetArrayLength()>24 || messages.GetArrayLength()%2!=0)
                        throw new InvalidDataException("Sohbet dosyasında tam mesaj çiftleri gerekli.");
                    string user=null;int index=0,total=prompt.Length;
                    foreach(JsonElement message in messages.EnumerateArray())
                    {
                        string role=ReadString(message,"role"),content=ReadString(message,"content");
                        if(role!=(index%2==0?"user":"assistant"))throw new InvalidDataException("Sohbet mesaj sırası geçersiz.");
                        total+=content.Length;
                        if(total>Conversation.MaximumContextCharacters)throw new InvalidDataException("Sohbet bağlam sınırını aşıyor.");
                        if(index%2==0){conversation.Prepare(content);user=content;}
                        else conversation.Complete(user,new ChatReply(content));
                        index++;
                    }
                    return conversation;
                }
            }
            catch(JsonException error){throw new InvalidDataException("Sohbet dosyası geçerli JSON içermiyor.",error);}
            catch(ArgumentException error){throw new InvalidDataException("Sohbet dosyasındaki alanlar geçersiz.",error);}
            catch(InvalidOperationException error){throw new InvalidDataException("Sohbet dosyasındaki veri türleri geçersiz.",error);}
        }
        private static string ReadString(JsonElement element,string property)
        {
            if(element.ValueKind!=JsonValueKind.Object || !element.TryGetProperty(property,out JsonElement value) || value.ValueKind!=JsonValueKind.String)
                throw new InvalidDataException("Sohbet dosyasında zorunlu alan eksik: "+property);
            return value.GetString();
        }
    }
}
