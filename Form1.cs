using System;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //FastMessageBox.Show(Evaluate(textBox1.Text));

            FastMessageBox.Show(Control.Eval("System.Windows.Forms.Form.ActiveForm.Hide();").ToString());
        }
    }
    static public class Control
    {
        static public object Eval(String expression)
        {
            System.Data.DataTable table = new System.Data.DataTable();
            return table.Compute(expression, String.Empty);
        }
    }
}
