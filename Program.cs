using System;
using System.IO;
using System.Windows.Forms;
namespace Chatbot
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool demo=args.Length==2 && args[0]=="--demo";
            if(args.Length>0 && !demo)
            {
                MessageBox.Show("Kullanım: Chatbot.exe veya Chatbot.exe --demo <çıktı-klasörü>");
                Environment.ExitCode=1;return;
            }
            var form=new Form1();
            if(demo)form.Shown+=async delegate
            {
                try { await form.RunDemoAsync(args[1]); }
                catch(Exception error)
                {
                    Environment.ExitCode=1;
                    try { Directory.CreateDirectory(args[1]);File.WriteAllText(Path.Combine(args[1],"demo-error.txt"),error.ToString()); }
                    catch(IOException) { }
                    catch(UnauthorizedAccessException) { }
                }
                finally { form.Close(); }
            };
            Application.Run(form);
        }
    }
}
