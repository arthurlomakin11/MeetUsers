using System;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Menu : UserControl
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void справочникПользователейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Users users = new Users();
            FormTools.ChangeForm(users);
        }

        private void справочникМагазиновToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shops shops = new Shops();
            FormTools.ChangeForm(shops);
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Visits visits = new Visits();
            FormTools.ChangeForm(visits);
            /*Form1 form = new Form1();
            FormTools.ChangeForm(form);*/
            /*Form2 form = new Form2();
            FormTools.ChangeForm(form);*/
        }
    }
}
