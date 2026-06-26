using System.Data.SqlClient;

namespace UniversityWPF.Data
{
    public static class Database
    {
        private const string ConnectionString =
            @"Server=HUAWEI;Database=Уневерситет;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}