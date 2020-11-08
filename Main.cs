using System;
using System.Drawing;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Main : Form
    {
        public Main(string userName)
        {
            InitializeComponent();


            greeting.Text += userName; // Здравствуйте, Имя пользователя
        }

        private void Main_Load(object sender, System.EventArgs e)
        {            
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
            Environment.Exit(0);
        }
    }
}
