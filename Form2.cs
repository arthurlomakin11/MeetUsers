using System;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'wageRateDataSet.WageRate' table. You can move, or remove it, as needed.
            wageRateTableAdapter.Fill(this.wageRateDataSet.WageRate);

            reportViewer1.RefreshReport();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
            Environment.Exit(0);
        }
    }
}
