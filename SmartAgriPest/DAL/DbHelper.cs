using Microsoft.Data.SqlClient;

namespace SmartAgriPest.DAL
{
    public static class DbHelper
    {
        private static string connectionString =
            @"Server=.\MSSQLSERVER03;
              Database=AgriPestDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
