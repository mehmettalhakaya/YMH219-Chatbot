using System.Drawing;
using System.Windows.Forms;
namespace Chatbot
{
    public class Form1 : Form
    {
        public Form1()
        {
            Text = "MTK Chatbot"; ClientSize = new Size(960, 780);
            StartPosition = FormStartPosition.CenterScreen; BackColor = Color.WhiteSmoke;
            Controls.Add(new Label { Text = "MTK - Chatbot", Location = new Point(24, 18), AutoSize = true, ForeColor = Color.MidnightBlue, Font = new Font("Segoe UI", 18, FontStyle.Bold) });
        }
    }
}
