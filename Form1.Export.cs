using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Chatbot
{
    partial class Form1
    {
        private void SaveFormImage()
        {
            using(var dialog=new SaveFileDialog{Title="Formun PNG çıktısını kaydet",Filter="PNG görüntüsü (*.png)|*.png",DefaultExt="png",AddExtension=true,FileName="sohbet-gorunumu.png"})
            {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try { ExportFormImage(dialog.FileName); Status("Formun PNG çıktısı kaydedildi.",Color.ForestGreen); }
                catch(Exception error)when(FileError(error)||error is ExternalException)
                { Status("PNG çıktısı kaydedilemedi. Başka bir konum seçin.",Color.Firebrick); }
            }
        }

        // Yalnız uygulamanın kendi kontrollerini çizer; masaüstünü veya imleci yakalamaz.
        // RichTextBox için kendi RTF yazdırma yolu kullanılır; DrawToBitmap metnini çizmez.
        internal void ExportFormImage(string path)
        {
            using(var image=new Bitmap(ClientSize.Width,ClientSize.Height))
            using(Graphics graphics=Graphics.FromImage(image))
            {
                graphics.Clear(BackColor);
                foreach(Control control in Controls)
                {
                    if(!control.Visible)continue;
                    using(var part=new Bitmap(control.Width,control.Height))
                    {
                        control.DrawToBitmap(part,new Rectangle(Point.Empty,part.Size));
                        graphics.DrawImageUnscaled(part,control.Location);
                    }
                }
                Point origin=rtbSohbet.Location;
                for(Control parent=rtbSohbet.Parent;parent!=this;parent=parent.Parent)origin.Offset(parent.Location);
                Rectangle content=new Rectangle(origin.X+4,origin.Y+4,rtbSohbet.ClientSize.Width-8,rtbSohbet.ClientSize.Height-8);
                graphics.FillRectangle(Brushes.White,content);
                float xFactor=1440f/graphics.DpiX,yFactor=1440f/graphics.DpiY;
                IntPtr device=graphics.GetHdc();
                try
                {
                    var range=new PrintRange
                    {
                        Device=device,Target=device,
                        Area=new NativeRect{Left=(int)(content.Left*xFactor),Top=(int)(content.Top*yFactor),Right=(int)(content.Right*xFactor),Bottom=(int)(content.Bottom*yFactor)},
                        Page=new NativeRect{Right=(int)(image.Width*xFactor),Bottom=(int)(image.Height*yFactor)},
                        Characters=new CharacterRange{Start=rtbSohbet.GetCharIndexFromPosition(new Point(2,2)),End=rtbSohbet.TextLength}
                    };
                    PrintRichText(rtbSohbet.Handle,0x0439,new IntPtr(1),ref range); // EM_FORMATRANGE
                    ReleaseRichTextPrint(rtbSohbet.Handle,0x0439,IntPtr.Zero,IntPtr.Zero);
                }
                finally { graphics.ReleaseHdc(device); }
                string full=Path.GetFullPath(path);
                string temporary=Path.Combine(Path.GetDirectoryName(full),"."+Guid.NewGuid().ToString("N")+".tmp");
                try
                {
                    image.Save(temporary,ImageFormat.Png);
                    if(File.Exists(full))File.Replace(temporary,full,null);else File.Move(temporary,full);
                }
                finally
                {
                    try { if(File.Exists(temporary))File.Delete(temporary); }
                    catch(IOException) { }
                    catch(UnauthorizedAccessException) { }
                }
            }
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left,Top,Right,Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        private struct CharacterRange { public int Start,End; }
        [StructLayout(LayoutKind.Sequential)]
        private struct PrintRange { public IntPtr Device,Target;public NativeRect Area,Page;public CharacterRange Characters; }
        [DllImport("user32.dll",EntryPoint="SendMessageW")]
        private static extern IntPtr PrintRichText(IntPtr control,int message,IntPtr wParam,ref PrintRange range);
        [DllImport("user32.dll",EntryPoint="SendMessageW")]
        private static extern IntPtr ReleaseRichTextPrint(IntPtr control,int message,IntPtr wParam,IntPtr lParam);
    }
}
