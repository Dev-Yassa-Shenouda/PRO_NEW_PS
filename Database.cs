using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace prison_systm
{
    internal static class Database
    {
        public static string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
               @"AttachDbFilename=|DataDirectory|\db.mdf;" +
               "Integrated Security=True";
        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(ConnectionString);

            try
            {
                con.Open();
                return con;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                con.Dispose();
                return null;
            }
        }
    }
}