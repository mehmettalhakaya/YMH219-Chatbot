using System.Drawing;
using System.Windows.Forms;

namespace Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components;
        private Panel pnlSohbet;
        private ComboBox cmbModel;
        private TextBox txtSistem, txtMesaj;
        private RichTextBox rtbSohbet;
        private Button btnYenile, btnYeni, btnGonder, btnIptal, btnKaydet, btnAc, btnKopyala;
        private Label lblDurum, lblSayac, lblBaglam, lblGitHub, lblImza;
        private ProgressBar progress;
        private Timer tmrImza;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources=new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Icon=(Icon)resources.GetObject("$this.Icon");
            SuspendLayout();
            Font = new Font("Segoe UI",10F);
            AutoScaleDimensions = new SizeF(96F,96F); AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960,830); BackColor = Color.WhiteSmoke;
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen; Text = "MTK Chatbot"; Name = "Form1";
            var title = LabelAt("MTK - Chatbot",24,16,900,36);
            title.Font = new Font("Segoe UI",18F,FontStyle.Bold); title.ForeColor = Color.MidnightBlue;
            var subtitle = LabelAt("Yerel modelle sohbet et; önceki mesajlarla bağlamı koru.",25,53,900,23);
            subtitle.ForeColor = Color.SlateGray;
            pnlSohbet = new Panel { Name="pnlSohbet", Location=new Point(20,84),Size=new Size(920,644),BackColor=Color.LightCyan,TabIndex=0 };
            pnlSohbet.Controls.Add(LabelAt("Yerel &model",18,10,360,23));
            cmbModel = new ComboBox { Name="cmbModel",AccessibleName="Yerel model",Location=new Point(18,36),Size=new Size(360,28),DropDownStyle=ComboBoxStyle.DropDownList,TabIndex=0 };
            btnYenile = ButtonAt("btnYenile","Modelleri &Yenile",395,32,190,36,1);
            btnYeni = ButtonAt("btnYeni","&Yeni Sohbet",602,32,300,36,2);
            pnlSohbet.Controls.Add(LabelAt("Sistem talimatı · Rolünü sohbet başlamadan önce düzenleyebilirsin",18,80,884,23));
            txtSistem = new TextBox { Name="txtSistem",AccessibleName="Sistem talimatı",Location=new Point(18,106),Size=new Size(884,48),Multiline=true,ScrollBars=ScrollBars.Vertical,MaxLength=1000,TabIndex=3,Text=Core.Conversation.DefaultPrompt };
            pnlSohbet.Controls.Add(LabelAt("Sohbet",18,164,884,23));
            rtbSohbet = new RichTextBox { Name="rtbSohbet",AccessibleName="Sohbet geçmişi",Location=new Point(18,190),Size=new Size(884,236),ReadOnly=true,BackColor=Color.White,BorderStyle=BorderStyle.FixedSingle,DetectUrls=false,Font=new Font("Segoe UI",11F),TabIndex=4 };
            lblDurum = LabelAt("Hazır · Model listesini yenile.",18,435,884,34); lblDurum.Name="lblDurum";
            lblDurum.Font=new Font("Segoe UI",10F,FontStyle.Bold); lblDurum.ForeColor=Color.ForestGreen;
            progress = new ProgressBar { Location=new Point(18,476),Size=new Size(884,4),Style=ProgressBarStyle.Marquee,Visible=false };
            txtMesaj = new TextBox { Name="txtMesaj",AccessibleName="Gönderilecek mesaj",Location=new Point(18,490),Size=new Size(700,72),Multiline=true,MaxLength=2000,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",11F),TabIndex=5 };
            btnGonder=ButtonAt("btnGonder","&Gönder",738,490,164,32,6);
            btnIptal=ButtonAt("btnIptal","İ&ptal",738,530,164,32,7);btnIptal.Enabled=false;
            lblSayac=LabelAt("0 / 2000 karakter · Ctrl+Enter: gönder",18,570,545,23);lblSayac.Name="lblSayac";lblSayac.ForeColor=Color.SlateGray;
            lblBaglam=LabelAt("Bağlam: 0 / 12 tur",600,570,302,23);lblBaglam.Name="lblBaglam";lblBaglam.TextAlign=ContentAlignment.TopRight;
            btnKaydet=ButtonAt("btnKaydet","Sohbeti &Kaydet",18,602,210,32,8);
            btnAc=ButtonAt("btnAc","Sohbet &Aç",245,602,210,32,9);
            btnKopyala=ButtonAt("btnKopyala","Son Yanıtı K&opyala",472,602,230,32,10);
            var local=LabelAt("Ollama · Yerel",720,606,182,23);local.ForeColor=Color.SlateGray;local.TextAlign=ContentAlignment.MiddleRight;
            pnlSohbet.Controls.AddRange(new Control[]{cmbModel,btnYenile,btnYeni,txtSistem,rtbSohbet,lblDurum,progress,txtMesaj,btnGonder,btnIptal,lblSayac,lblBaglam,btnKaydet,btnAc,btnKopyala,local});
            lblGitHub=LabelAt("GitHub: mehmettalhakaya",20,745,920,30);lblGitHub.Name="lblGitHub";
            lblImza=LabelAt("mtkaya.me",20,785,920,30);lblImza.Name="lblImza";
            foreach(var label in new[]{lblGitHub,lblImza}){label.Font=new Font("Segoe UI",15.75F,FontStyle.Bold);label.TextAlign=ContentAlignment.MiddleCenter;label.ForeColor=Color.MidnightBlue;}
            tmrImza=new Timer(components){Interval=50};
            Controls.AddRange(new Control[]{title,subtitle,pnlSohbet,lblGitHub,lblImza});
            ResumeLayout(false);
        }
        private static Label LabelAt(string text,int x,int y,int width,int height)
        {return new Label{Text=text,Location=new Point(x,y),Size=new Size(width,height)};}
        private static Button ButtonAt(string name,string text,int x,int y,int width,int height,int tab)
        {
            var button=new Button{Name=name,Text=text,Location=new Point(x,y),Size=new Size(width,height),TabIndex=tab,BackColor=Color.MidnightBlue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            button.FlatAppearance.BorderSize=0;return button;
        }
    }
}
