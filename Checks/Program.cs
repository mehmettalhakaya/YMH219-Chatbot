using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Core;

namespace Chatbot.Checks
{
    internal static class Program
    {
        private const string Success = "{\"done\":true,\"message\":{\"role\":\"assistant\",\"content\":\"Merhaba dünya\"}}";
        private static readonly List<string> passed = new List<string>();
        private static Conversation New() { return new Conversation("qwen2.5:1.5b", Conversation.DefaultPrompt); }
        private static int Main(string[] args)
        {
            try { Run(args).GetAwaiter().GetResult(); return 0; }
            catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        }
        private static async Task Run(string[] args)
        {
            Check("Boş mesaj reddediliyor", () => Throws<ArgumentException>(() => New().Prepare(" ")));
            Check("2000 karakter girdi sınırı", () => Throws<ArgumentException>(() => New().Prepare(new string('a',2001))));
            Check("Bilinmeyen mesaj rolü reddediliyor", () => Throws<ArgumentException>(() => new ChatMessage("tool", "x")));
            Check("Sistem talimatı sınırı", () => Throws<ArgumentException>(() => new Conversation("model",new string('x',1001))));
            Check("Hazırlanan istek geçmişi değiştirmiyor", () => {var c=New();var p=c.Prepare("Merhaba");Assert(c.Messages.Count==0 && p.Count==2 && p[0].Role=="system");});
            Check("İkinci istek önceki mesaj çiftini içeriyor", () => {var c=New();c.Complete("Kodum Lale",new ChatReply("Tamam"));var p=c.Prepare("Kodum ne?");Assert(p.Count==4 && p[1].Content=="Kodum Lale" && p[2].Role=="assistant" && p[3].Role=="user");});
            Check("Geçmiş görüntüsü sonraki eklemelerden bağımsız", () => {var c=New();var snapshot=c.Messages;c.Complete("a",new ChatReply("b"));Assert(snapshot.Count==0);});
            Check("12 tur sınırı tam çiftleri koruyor", () => {var c=New();for(int i=0;i<15;i++)c.Complete("u"+i,new ChatReply("a"+i));Assert(c.Messages.Count==24 && c.Messages[0].Content=="u3");});
            Check("Karakter sınırında bağlam tam çiftlerle daraltılıyor", () => {var c=New();for(int i=0;i<8;i++)c.Complete(new string('u',1500),new ChatReply(new string('a',1500)));var p=c.Prepare(new string('n',2000));Assert(p.Sum(x=>x.Content.Length)<=Conversation.MaximumContextCharacters && p.Count%2==0 && p[1].Role=="user");});
            await CheckAsync("UTF-8 JSON yanıtı çözümleniyor", async()=>Assert((await Reply(Success)).Content=="Merhaba dünya"));
            await CheckAsync("POST gövdesi önceki bağlamı içeriyor", async()=>
            {
                var c=New();c.Complete("Kodum: Lale",new ChatReply("Hatırlıyorum"));
                using(var service=Service(async(r,t)=>
                {
                    string body=await r.Content.ReadAsStringAsync();
                    Assert(r.Method==HttpMethod.Post && r.RequestUri.AbsoluteUri==ChatServisi.Endpoint+"api/chat");
                    Assert(r.Content.Headers.ContentType.MediaType=="application/json" && body.Contains("\"stream\":false") && body.Contains("assistant") && body.Contains("Kodum"));
                    Assert(!r.Headers.Contains("Authorization")); return Json(Success);
                }))await service.SendAsync(c.Model,c.Prepare("Kodum ne?"),CancellationToken.None);
            });
            await CheckAsync("Yalnız yerel modeller listeleniyor", async()=>
            {
                using(var s=Service((r,t)=>Task.FromResult(Json("{\"models\":[{\"name\":\"qwen2.5:1.5b\"},{\"name\":\"remote:cloud\"},{\"name\":\"remote\",\"remote_host\":\"https://example.com\"},{\"name\":\"qwen2.5:1.5b\"}]}"))))
                {var models=await s.ListModelsAsync(CancellationToken.None);Assert(models.Count==1 && models[0]=="qwen2.5:1.5b");}
            });
            await CheckAsync("Bulut model adı gönderilmiyor",async()=>{using(var s=Service((r,t)=>Task.FromResult(Json(Success))))await ThrowsAsync<ArgumentException>(()=>s.SendAsync("x:cloud",New().Prepare("x"),CancellationToken.None));});
            await Expect("Bozuk JSON", "{");
            await Expect("Yanlış JSON kökü", "[]");
            await Expect("Eksik done alanı", "{\"message\":{\"role\":\"assistant\",\"content\":\"x\"}}");
            await Expect("Tamamlanmamış yanıt", "{\"done\":false,\"message\":{\"role\":\"assistant\",\"content\":\"x\"}}");
            await Expect("Sayı türünde rol alanı", "{\"done\":true,\"message\":{\"role\":3,\"content\":\"x\"}}");
            await Expect("Boş bot yanıtı", "{\"done\":true,\"message\":{\"role\":\"assistant\",\"content\":\" \"}}");
            await Expect("API hata alanı", "{\"error\":\"error\"}");
            await CheckAsync("Üretim sınırına ulaşma bildiriliyor",async()=>Assert((await Reply(Success.Substring(0,Success.Length-1)+",\"done_reason\":\"length\"}")).Truncated));
            await CheckAsync("HTTP 404 model hatası",()=>ThrowsAsync<ChatServiceException>(()=>Reply("{}",HttpStatusCode.NotFound),"model"));
            await CheckAsync("HTTP 500 servis hatası",()=>ThrowsAsync<ChatServiceException>(()=>Reply("{}",HttpStatusCode.InternalServerError),"500"));
            await CheckAsync("1 MiB yanıt sınırı",()=>ThrowsAsync<ChatServiceException>(()=>Reply(new string('x',1048577)),"boyut"));
            await CheckAsync("Bağlantı hatası anlaşılır biçimde dönüyor",async()=>{using(var s=Service((r,t)=>{throw new HttpRequestException("offline");}))await ThrowsAsync<ChatServiceException>(()=>s.SendAsync("model",New().Prepare("x"),CancellationToken.None),"bağlanılamadı");});
            await CheckAsync("Zaman aşımı",async()=>{using(var s=Waiting(40))await ThrowsAsync<ChatServiceException>(()=>s.SendAsync("model",New().Prepare("x"),CancellationToken.None),"zaman aşımı");});
            await CheckAsync("Kullanıcı iptali",async()=>{using(var s=Waiting(5000))using(var c=new CancellationTokenSource(40))await ThrowsAsync<OperationCanceledException>(()=>s.SendAsync("model",New().Prepare("x"),c.Token));});
            await CheckAsync("Dispose sonrası çağrı reddediliyor",async()=>{var s=Waiting(100);s.Dispose();await ThrowsAsync<ObjectDisposedException>(()=>s.SendAsync("model",New().Prepare("x"),CancellationToken.None));});
            string testDir=Path.Combine(Path.GetTempPath(),"Chatbot-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(testDir);
            Check("JSON kaydı bağlamı kayıpsız geri açıyor",()=>
            {
                var c=New();c.Complete("İstanbul",new ChatReply("Türkçe yanıt"));string path=Path.Combine(testDir,"chat.json");ConversationStore.Save(path,c);
                var loaded=ConversationStore.Load(path);Assert(loaded.Model==c.Model && loaded.SystemPrompt==c.SystemPrompt && loaded.Messages.Count==2 && loaded.Messages[1].Content=="Türkçe yanıt");
            });
            Check("Mevcut sohbet dosyası atomik yenileniyor",()=>
            {
                var c=New();string path=Path.Combine(testDir,"replace.json");ConversationStore.Save(path,c);c.Complete("a",new ChatReply("b"));ConversationStore.Save(path,c);Assert(ConversationStore.Load(path).Messages.Count==2);
            });
            Check("Bozuk sohbet dosyası reddediliyor",()=>{string path=Path.Combine(testDir,"bad.json");File.WriteAllText(path,"{");Throws<InvalidDataException>(()=>ConversationStore.Load(path));});
            Check("Tek kalan kullanıcı mesajı reddediliyor",()=>
            {
                string path=Path.Combine(testDir,"odd.json");File.WriteAllText(path,"{\"version\":1,\"model\":\"model\",\"systemPrompt\":\"test\",\"messages\":[{\"role\":\"user\",\"content\":\"x\"}]}");Throws<InvalidDataException>(()=>ConversationStore.Load(path));
            });
            Check("Desteklenmeyen dosya sürümü reddediliyor",()=>{string path=Path.Combine(testDir,"version.json");File.WriteAllText(path,"{\"version\":2}");Throws<InvalidDataException>(()=>ConversationStore.Load(path));});
            Check("512 KiB dosya sınırı",()=>{string path=Path.Combine(testDir,"huge.json");File.WriteAllText(path,new string('x',524289));Throws<InvalidDataException>(()=>ConversationStore.Load(path));});
            if(args.Contains("--live"))
            {
                using(var s=new ChatServisi())
                {
                    var models=await s.ListModelsAsync(CancellationToken.None);Assert(models.Count>0);
                    string model=models.FirstOrDefault(x=>x=="qwen3.5:4b")??models.FirstOrDefault(x=>x=="qwen2.5:1.5b")??models[0];
                    var c=new Conversation(model,"Türkçe ve kısa yanıt ver. Kullanıcının söylediklerini hatırla.");
                    string first="Deneme kodum MaviLale42. Bunu hatırla ve yalnız Tamam yaz.";
                    var a=await s.SendAsync(model,c.Prepare(first),CancellationToken.None);c.Complete(first,a);
                    var b=await s.SendAsync(model,c.Prepare("Deneme kodum neydi? Yalnız kodu yaz."),CancellationToken.None);
                    Console.WriteLine("LIVE MODEL: "+model+"; ilk: "+a.Content+"; bağlam yanıtı: "+b.Content);Assert(b.Content.Contains("MaviLale42"));
                }
            }
            string report=args.FirstOrDefault(x=>x!="--live");
            if(report!=null){Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(report)));File.WriteAllText(report,"# Davranış kontrolleri\n\n"+passed.Count+" kontrol geçti.\n\n"+string.Join("\n",passed.Select(x=>"- PASS: "+x))+"\n\nHTTP hata durumları kontrollü taşıyıcıyla üretilir. Canlı yerel LLM bağlam denemesi `--live` ile ayrıca çalışır.\n",new UTF8Encoding(false));}
            Console.WriteLine(passed.Count+" kontrol geçti.");
        }
        private static Task Expect(string name,string json){return CheckAsync(name,()=>ThrowsAsync<ChatServiceException>(()=>Reply(json)));}
        private static async Task<ChatReply> Reply(string json,HttpStatusCode code=HttpStatusCode.OK){using(var s=Service((r,t)=>Task.FromResult(Json(json,code))))return await s.SendAsync("model",New().Prepare("Merhaba"),CancellationToken.None);}
        private static ChatServisi Service(Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> action){return new ChatServisi(new Handler(action),TimeSpan.FromSeconds(3));}
        private static ChatServisi Waiting(int ms){return new ChatServisi(new Handler(async(r,t)=>{await Task.Delay(Timeout.Infinite,t);return Json("{}");}),TimeSpan.FromMilliseconds(ms));}
        private static HttpResponseMessage Json(string json,HttpStatusCode code=HttpStatusCode.OK){return new HttpResponseMessage(code){Content=new StringContent(json,Encoding.UTF8,"application/json")};}
        private static void Assert(bool condition){if(!condition)throw new Exception("Kontrol başarısız.");}
        private static void Check(string name,Action a){a();passed.Add(name);Console.WriteLine("PASS "+name);}
        private static async Task CheckAsync(string name,Func<Task> a){await a();passed.Add(name);Console.WriteLine("PASS "+name);}
        private static void Throws<T>(Action a)where T:Exception{try{a();}catch(T){return;}throw new Exception(typeof(T).Name+" bekleniyordu.");}
        private static async Task ThrowsAsync<T>(Func<Task> a,string part=null)where T:Exception{try{await a();}catch(T e){if(part!=null)Assert(e.Message.Contains(part));return;}throw new Exception(typeof(T).Name+" bekleniyordu.");}
        private sealed class Handler:HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> action;
            public Handler(Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> action){this.action=action;}
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r,CancellationToken t){return action(r,t);}
        }
    }
}
