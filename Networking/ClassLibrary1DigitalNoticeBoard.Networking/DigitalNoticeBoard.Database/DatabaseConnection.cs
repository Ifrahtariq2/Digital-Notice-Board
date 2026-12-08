
using System;
using System.Data.SqlClient;

namespace DigitalNoticeBoard.Database
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Data Source=localhost;Initial Catalog=DigitalNoticeBoardDB;Integrated Security=True;";

        // Create and return a database connection
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Test whether SQL Server connection works
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }
    }
}
