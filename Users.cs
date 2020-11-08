using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();

            dataGridView1.DataError += DataGridView_DataError;
        }

        private void Users_Load(object sender, EventArgs e)
        {
            shopsTableAdapter.Fill(meetUsersDataSet4.shops);

            wage_rate_typesTableAdapter.Fill(meetUsersDataSet3.wage_rate_types);

            wageRateTableAdapter.Fill(meetUsersDataSet.wage_rate);

            users_typesTableAdapter.Fill(meetUsersDataSet1.users_types);

            usersTableAdapter.Fill(meetUsersDataSet.users);

            dataGridView1.Sort(dataGridViewTextBoxColumn2, ListSortDirection.Ascending);
        }        
        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                usersTableAdapter.Update(meetUsersDataSet);
                wageRateTableAdapter.Update(meetUsersDataSet);
            }
            catch(Exception ex)
            {
                if (ex.Message == @"Cannot insert the value NULL into column 'type', table 'MeetUsers.dbo.wage rate'; column does not allow nulls. INSERT fails.
The statement has been terminated.") 
                {
                    FastMessageBox.Show("Вы не полностью заполнили поля!", true);
                }
            }
        }
        
        void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = false;

            MessageBox.Show("Вы не ввели нужные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dataGridView1_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            int typeId = getColumnId("type");
            e.Row.Cells[typeId].Value = 5; // Сделать человека работником
        }
        
        private int getColumnId(string name)
        {
            int id = -1;
            foreach(DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.DataPropertyName == name)
                    id = column.Index;
            }
            return id;
        }

        private void Users_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.ExitThread();
            Environment.Exit(0);
        }
    }
}
