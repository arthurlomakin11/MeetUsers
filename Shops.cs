using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Shops : Form
    {
        public Shops()
        {
            InitializeComponent();
        }

        private void Shops_Load(object sender, EventArgs e)
        {            
            shopsTableAdapter.Fill(meetUsersDataSet4.shops);

            dataGridView1.Sort(nameDataGridViewTextBoxColumn, ListSortDirection.Ascending);
        }

        private void save_Click(object sender, EventArgs e)
        {
            shopsTableAdapter.Update(meetUsersDataSet4);
        }

        private void Shops_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
            Environment.Exit(0);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new System.NotImplementedException();
        }
    }
}
