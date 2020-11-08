using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MeetUsers
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();

            panel1.Location = new Point(                               //                                                                            
                    ClientSize.Width / 2 - panel1.Size.Width / 2,      // Центрировать панель входа
                    ClientSize.Height / 2 - panel1.Size.Height / 2);   //
            panel1.Anchor = AnchorStyles.None; 
        }


        [Obsolete]
        private void button1_Click(object sender, EventArgs e)
        {            
            using (SqlConnection connection = new SqlConnection(SQL.connectionString))
            {
                connection.Open();
                
                SqlCommand command = new SqlCommand("SELECT * FROM users INNER JOIN [users types] ON users.type=[users types].id WHERE login=@login and password=@password and access=1", connection);
                command.Parameters.Add("@login", textBox1.Text);
                command.Parameters.Add("@password", textBox2.Text);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    Form main = new Main((string) reader.GetValue(reader.GetOrdinal("name")));
                    FormTools.ChangeForm(main);
                }
                else
                {
                    MessageBox.Show("Пользователя с таким логином и паролем нет в базе или он не имеет нужных прав", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void Main_Load(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form main = new Main(" ");
            FormTools.ChangeForm(main);
        }
    }
}
