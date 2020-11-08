using System;
using System.Data;
using System.Data.SqlClient;

namespace MeetUsers
{
    static class SQL
    {
        public static readonly string connectionString = "Data Source=localhost;Initial Catalog=MeetUsers;Persist Security Info=True;User ID=admin;Password=lomakin1";
        public static DataTable Execute(string query)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                DataTable dt = new DataTable();
                dt.Load(dr);

                cmd.Cancel();
                conn.Close();

                return dt;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (conn != null)
                    conn.Close();
            }
        }
    }
}
