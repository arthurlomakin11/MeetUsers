using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Visits : Form
    {
        public Visits()
        {
            InitializeComponent();
            DateTime date = ServerTime.Now;

            dateFrom.MaxDate = date;
            dateTo.MaxDate = date;

            dateFrom.Value = date;
            dateTo.Value = date;
        }

        private void Visits_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'meetUsersDataSet.users' table. You can move, or remove it, as needed.
            usersTableAdapter.Fill(meetUsersDataSet.users);
            // TODO: This line of code loads data into the 'meetUsersDataSet4.shops' table. You can move, or remove it, as needed.
            shopsTableAdapter.Fill(meetUsersDataSet4.shops);
            users_logsTableAdapter.Fill(usersLogsDataSet.users_logs);

            dataGridView2.Sort(nameDataGridViewTextBoxColumn, ListSortDirection.Ascending);

            shopsBindingSource.Sort = "name";

            labelTotal.Text = "";
            labelTotalPageUsers.Text = "";
        }

        private void applyButtton_Click(object sender, EventArgs e)
        {
            DateTime dateStart = dateFrom.Value;
            DateTime dateEnd = dateTo.Value.AddDays(1);

            if ((dateEnd - dateStart).TotalDays >= 0)
            {
                var conn = new SqlConnection(SQL.connectionString);

                string dateStartString = dateStart.ToString("dd.MM.yyyy");
                string dateEndString = dateEnd.ToString("dd.MM.yyyy");

                string shopName = (string)comboBoxShop.SelectedValue;

                string cmdText = $@"EXEC getWageRateByShop '{dateStartString}', '{dateEndString}', '{shopName}'";
                SqlCommand command = new SqlCommand(cmdText, conn);


                textBox1.Text = command.CommandText;

                DataTable dt = SQL.Execute(command.CommandText);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns["invalid"].Visible = false;

                if (dataGridView1.Rows.Count > 0)
                {
                    labelTotal.Text = $"Итого: {Sum(dataGridView1)}";
                }
                else
                {
                    labelTotal.Text = "";
                }

                dataGridView1.Sort(dataGridView1.Columns[0], ListSortDirection.Ascending);
            }
            else
            {
                MessageBox.Show("Вы выбрали начальную дату больше, чем конечную!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CheckInvalidRows(DataGridView dataGridView)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if ((int)row.Cells["invalid"].Value == 1)
                {
                    DataGridViewCellStyle style = new DataGridViewCellStyle // задать стиль
                    {
                        BackColor = Color.Pink
                    };
                    row.DefaultCellStyle = style;
                }
            }
        }

        private void dataGridView2_Click(object sender, EventArgs e)
        {
            DateTime dateStart = dateFrom.Value;
            DateTime dateEnd = dateTo.Value.AddDays(1);

            if (dataGridView2.SelectedRows.Count != 0)
            {
                var selectedRowIndex = dataGridView2.SelectedCells[0].RowIndex;
                var conn = new SqlConnection(SQL.connectionString);

                int id = (int)dataGridView2.Rows[selectedRowIndex].Cells[0].Value;

                string cmdText = $@"EXEC GetWageRateById 
                '{dateStart:dd.MM.yyyy}',
                '{dateEnd:dd.MM.yyyy}',
                {id}";

                SqlCommand command = new SqlCommand(cmdText, conn);

                DataTable dt = SQL.Execute(command.CommandText);

                dataGridView3.DataSource = dt;

                if (dataGridView3.Rows.Count > 0)
                {
                    labelTotalPageUsers.Text = $"Итого: {Sum(dataGridView3)}";
                }

                dataGridView3.Columns["invalid"].Visible = false;

                CheckInvalidRows(dataGridView3);
            }
        }

        private decimal Sum(DataGridView dataGridView)
        {
            decimal total = 0; // посчитать сумму ставок
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells["Ставка"].Value.ToString() != "")
                {
                    total += (decimal)row.Cells["Ставка"].Value;
                }
            }
            return total;
        }

        private void dataGridView1_Sorted(object sender, EventArgs e)
        {
            CheckInvalidRows(dataGridView1);
        }

        private void dataGridView3_Sorted(object sender, EventArgs e)
        {
            CheckInvalidRows(dataGridView3);
        }

        private void Visits_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
            Environment.Exit(0);
        }

        private void menu1_Load(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }
    }
}
