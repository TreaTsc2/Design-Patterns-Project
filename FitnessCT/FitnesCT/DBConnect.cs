using System.Data.SqlClient;

namespace FitnessCT
{
    public class DBConnect
    {
        
        private const string connectionString = 
            "Server=localhost\\SQLEXPRESS;Database=FitnessCT;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
