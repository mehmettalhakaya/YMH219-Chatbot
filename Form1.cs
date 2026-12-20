using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chatbot.Core;
namespace Chatbot
{
    public partial class Form1 : Form
    {
        private readonly IChatService service;
        private Conversation conversation;
        private CancellationTokenSource pending;
        private bool closeRequested;
        private double signatureAngle;
        public Form1() : this(new ChatServisi()) { }
        public Form1(IChatService service)
        {
            this.service = service ?? throw new ArgumentNullException(nameof(service));
            InitializeComponent();
            DoubleBuffered = true;
            Load += async delegate { tmrImza.Start(); await RefreshModelsAsync(); };
            btnYenile.Click += async delegate { await RefreshModelsAsync(); };
            btnGonder.Click += async delegate { await SendAsync(); };
            btnIptal.Click += delegate { pending?.Cancel(); Status("İstek iptal ediliyor…",Color.SlateGray); };
            btnYeni.Click += delegate
            {
                if(conversation?.Messages.Count>0 && MessageBox.Show(this,"Mevcut sohbeti kapatıp yeni bir sohbet başlatılsın mı? Kaydetmediğin mesajlar kaybolur.","Yeni sohbet",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                conversation=null;rtbSohbet.Clear();txtMesaj.Clear();UpdateControls();Status("Yeni sohbet hazır. Modeli ve sistem talimatını seçebilirsin.",Color.ForestGreen);txtMesaj.Focus();
            };
            btnKopyala.Click += delegate
            {
                try { string last=conversation?.Messages.LastOrDefault()?.Content;if(!string.IsNullOrEmpty(last)){Clipboard.SetText(last);Status("Son bot yanıtı panoya kopyalandı.",Color.ForestGreen);} }
                catch(ExternalException){Status("Panoya erişilemedi. Tekrar deneyin.",Color.Firebrick);}
            };
            btnKaydet.Click += delegate { SaveConversation(); };
            btnAc.Click += delegate { OpenConversation(); };
            btnGorsel.Click += delegate { SaveFormImage(); };
            txtMesaj.TextChanged += delegate { lblSayac.Text=txtMesaj.Text.Length+" / 2000 karakter · Ctrl+Enter: gönder"; };
            tmrImza.Tick += delegate
            {
                const double turn=2*Math.PI;signatureAngle=(signatureAngle+0.035)%turn;
                lblGitHub.ForeColor=lblImza.ForeColor=Color.FromArgb(Channel(signatureAngle),Channel(signatureAngle+turn/3),Channel(signatureAngle+2*turn/3));
            };
            FormClosing += delegate(object sender,FormClosingEventArgs e)
            {
                if(pending!=null){closeRequested=true;pending.Cancel();e.Cancel=true;return;}
                tmrImza.Stop();service.Dispose();
            };
            UpdateControls();
        }
        private async Task RefreshModelsAsync()
        {
            if(pending!=null)return;
            pending=new CancellationTokenSource();UpdateControls();Status("Yerel model listesi alınıyor…",Color.DarkGoldenrod);
            try
            {
                var models=await service.ListModelsAsync(pending.Token);
                if(closeRequested)return;
                string previous=cmbModel.SelectedItem as string;
                cmbModel.Items.Clear();foreach(string model in models)cmbModel.Items.Add(model);
                if(models.Count>0)cmbModel.SelectedItem=models.Contains(previous)?previous:models.FirstOrDefault(m=>m=="qwen3.5:4b")??models.FirstOrDefault(m=>m=="qwen2.5:1.5b")??models[0];
                Status(models.Count>0?"Ollama hazır · Model seçip mesaj yazabilirsin.":"Yerel model yok. Önce Ollama ile bir sohbet modeli indirip listeyi yenile.",models.Count>0?Color.ForestGreen:Color.Firebrick);
            }
            catch(ChatServiceException error){Status(error.Message,Color.Firebrick);}
            catch(OperationCanceledException){Status("Model listesi isteği iptal edildi.",Color.SlateGray);}
            finally{FinishWork();}
        }
        private async Task SendAsync()
        {
            if(pending!=null)return;
            string text=txtMesaj.Text.Trim();System.Collections.Generic.IReadOnlyList<ChatMessage> messages;
            try
            {
                if(conversation==null || conversation.Messages.Count==0)conversation=new Conversation(cmbModel.SelectedItem as string,txtSistem.Text);
                messages=conversation.Prepare(text);
            }
            catch(ArgumentException error){Status(error.Message,Color.Firebrick);return;}
            pending=new CancellationTokenSource();UpdateControls();Status("Model yanıt hazırlıyor… İlk yükleme biraz sürebilir.",Color.DarkGoldenrod);
            try
            {
                ChatReply reply=await service.SendAsync(conversation.Model,messages,pending.Token);
                if(closeRequested)return;
                conversation.Complete(text,reply);txtMesaj.Clear();RenderConversation();
                Status(reply.Truncated?"Yanıt üretim sınırında kesildi. Devam etmesini isteyebilirsin.":"Yanıt alındı · Önceki mesajlar bağlamda tutuluyor.",reply.Truncated?Color.DarkGoldenrod:Color.ForestGreen);
            }
            catch(ChatServiceException error){Status(error.Message,Color.Firebrick);}
            catch(OperationCanceledException){Status("İstek iptal edildi. Mesaj geçmişe eklenmedi.",Color.SlateGray);}
            finally{FinishWork();}
        }
        private void FinishWork()
        {
            pending.Dispose();pending=null;
            if(closeRequested){Close();return;}
            UpdateControls();txtMesaj.Focus();
        }
        private void RenderConversation()
        {
            rtbSohbet.Clear();
            if(conversation==null)return;
            foreach(ChatMessage message in conversation.Messages)
            {
                rtbSohbet.SelectionStart=rtbSohbet.TextLength;
                rtbSohbet.SelectionColor=message.Role=="user"?Color.MidnightBlue:Color.DarkGreen;
                rtbSohbet.AppendText((message.Role=="user"?"Sen":"Bot")+": "+message.Content+Environment.NewLine+Environment.NewLine);
            }
            rtbSohbet.SelectionStart=rtbSohbet.TextLength;rtbSohbet.ScrollToCaret();
        }
        private void UpdateControls()
        {
            bool busy=pending!=null,hasHistory=conversation?.Messages.Count>0;
            cmbModel.Enabled=!busy&&!hasHistory;txtSistem.ReadOnly=busy||hasHistory;
            btnYenile.Enabled=!busy&&!hasHistory;btnYeni.Enabled=!busy;
            btnGonder.Enabled=!busy&&cmbModel.SelectedItem!=null;btnIptal.Enabled=busy;
            btnKopyala.Enabled=!busy&&hasHistory;txtMesaj.ReadOnly=busy;
            btnKaydet.Enabled=!busy&&hasHistory;btnAc.Enabled=!busy;
            btnGorsel.Enabled=!busy;
            progress.Visible=busy;lblBaglam.Text="Bağlam: "+(conversation?.Messages.Count/2??0)+" / 12 tur";
            foreach(Button button in new[]{btnYenile,btnYeni,btnGonder,btnIptal,btnKopyala,btnKaydet,btnAc,btnGorsel})
            {button.BackColor=button.Enabled?Color.MidnightBlue:Color.Gainsboro;button.ForeColor=button.Enabled?Color.White:Color.DimGray;}
        }
        private void Status(string text,Color color){lblDurum.Text=text;lblDurum.ForeColor=color;}
        private void SaveConversation()
        {
            if(conversation==null)return;
            using(var dialog=new SaveFileDialog{Title="Sohbeti kaydet",Filter="Sohbet JSON (*.json)|*.json",DefaultExt="json",AddExtension=true,FileName="sohbet.json"})
            {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try{ConversationStore.Save(dialog.FileName,conversation);Status("Sohbet JSON dosyasına kaydedildi.",Color.ForestGreen);}
                catch(Exception error)when(FileError(error)){Status("Sohbet kaydedilemedi. Başka bir konum seçin.",Color.Firebrick);}
            }
        }
        private void OpenConversation()
        {
            using(var dialog=new OpenFileDialog{Title="Sohbet aç",Filter="Sohbet JSON (*.json)|*.json"})
            {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try
                {
                    Conversation candidate=ConversationStore.Load(dialog.FileName);
                    if(conversation?.Messages.Count>0 && MessageBox.Show(this,"Mevcut sohbet yerine dosyadaki sohbet açılsın mı? Kaydetmediğin mesajlar kaybolur.","Sohbet aç",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                    if(!cmbModel.Items.Contains(candidate.Model))cmbModel.Items.Add(candidate.Model);
                    cmbModel.SelectedItem=candidate.Model;txtSistem.Text=candidate.SystemPrompt;
                    conversation=candidate;txtMesaj.Clear();RenderConversation();UpdateControls();
                    Status("Sohbet açıldı · Sonraki mesajda bu bağlam kullanılacak.",Color.ForestGreen);
                }
                catch(Exception error)when(FileError(error)){Status("Sohbet açılamadı: "+error.Message,Color.Firebrick);}
            }
        }
        private static bool FileError(Exception error)
        {return error is IOException || error is InvalidDataException || error is UnauthorizedAccessException || error is ArgumentException || error is NotSupportedException;}
        private static int Channel(double angle){return (int)Math.Round(95+55*Math.Sin(angle));}
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
        {
            if(keyData==(Keys.Control|Keys.Enter)){btnGonder.PerformClick();return true;}
            if(keyData==Keys.Escape&&pending!=null){btnIptal.PerformClick();return true;}
            return base.ProcessCmdKey(ref msg,keyData);
        }
    }
}
