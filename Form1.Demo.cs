using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Chatbot.Core;

namespace Chatbot
{
    partial class Form1
    {
        // Uygulama içi deneme: aynı gönderme/iptal olayları ve gerçek yerel servis kullanılır.
        // Başka bir uygulamaya giriş göndermez. PNG'ler formun kendi dışa aktarma yolundan gelir.
        internal async Task RunDemoAsync(string outputDirectory)
        {
            string output=Path.GetFullPath(outputDirectory);
            Directory.CreateDirectory(output);
            if(Directory.EnumerateFileSystemEntries(output).Any())throw new IOException("Demo için boş bir çıktı klasörü seçin.");
            while(pending!=null)await Task.Delay(50);
            if(cmbModel.SelectedItem==null)throw new InvalidOperationException("Demo için Ollama ve yerel bir model hazır olmalıdır.");
            var checks=new List<string>();
            var frames=new List<DemoFrame>();
            Action<bool,string> check=(condition,name)=>{if(!condition)throw new InvalidOperationException(name);checks.Add(name);};
            Func<int,Task> capture=async duration=>
            {
                await Task.Delay(100);
                string file=frames.Count.ToString("D3")+".png";
                ExportFormImage(Path.Combine(output,file));
                frames.Add(new DemoFrame{File=file,Duration=duration});
            };
            string first="Deneme kodum MaviLale42. Bunu hatırla ve yalnız Tamam yaz.";
            txtMesaj.Text=first;
            await capture(1000);
            Task sending=SendAsync();
            check(pending!=null&&!btnGonder.Enabled&&btnIptal.Enabled,"Beklerken Gönder kapalı, İptal açık");
            await capture(750);
            await sending;
            check(conversation.Messages.Count==2&&rtbSohbet.Text.Contains("Bot:"),"İlk gerçek model yanıtı sohbet alanına yazıldı");
            check(txtMesaj.TextLength==0,"Başarılı gönderimden sonra giriş temizlendi");
            await capture(1700);
            txtMesaj.Text="Deneme kodum neydi? Yalnız kodu yaz.";
            await capture(1000);
            sending=SendAsync();
            await capture(750);
            await sending;
            check(conversation.Messages.Count==4&&conversation.Messages.Last().Content.Contains("MaviLale42"),"İkinci yanıtta önceki mesajın bağlamı korundu");
            check(rtbSohbet.Text.Contains(conversation.Messages.Last().Content)&&btnKaydet.Enabled,"Yanıt, bağlam sayacı ve kayıt kontrolü güncellendi");
            await capture(1900);
            string before=rtbSohbet.Text;
            string sessionPath=Path.Combine(output,"demo-session.json");
            ConversationStore.Save(sessionPath,conversation);
            conversation=ConversationStore.Load(sessionPath);
            RenderConversation();UpdateControls();
            check(rtbSohbet.Text==before,"JSON kaydı açılınca sohbet metni kayıpsız geri geldi");
            Status("Sohbet JSON olarak kaydedildi ve bağlamıyla geri açıldı.",Color.ForestGreen);
            await capture(1300);
            string cancelled="Uzun bir hikaye yaz; en az 30 paragraf olsun.";
            txtMesaj.Text=cancelled;
            sending=SendAsync();
            btnIptal.PerformClick();
            await sending;
            check(conversation.Messages.Count==4&&txtMesaj.Text==cancelled&&lblDurum.Text.Contains("iptal"),"İptal düğmesi geçmişi değiştirmedi ve giriş metnini korudu");
            check(btnGonder.Enabled&&!btnIptal.Enabled,"İptalden sonra kontroller normale döndü");
            await capture(1300);
            var report=new
            {
                status="passed",model=conversation.Model,
                imageMethod="Application-owned WinForms control rendering; RichTextBox uses its native RTF print path.",
                checks,
                messages=conversation.Messages.Select(m=>new{role=m.Role,content=m.Content}).ToArray(),
                frames
            };
            File.WriteAllText(Path.Combine(output,"demo-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}),new UTF8Encoding(false));
        }
        private sealed class DemoFrame
        {
            public string File{get;set;}
            public int Duration{get;set;}
        }
    }
}
