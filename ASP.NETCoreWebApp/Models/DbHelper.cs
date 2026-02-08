using Microsoft.Data.SqlClient;

namespace ASP.NETCoreWebApp.Models
{
    public class DbHelper
    {
        private readonly string connectionString;

        public DbHelper(IConfiguration configuration)
        {
            connectionString=configuration.GetConnectionString("myDbConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
