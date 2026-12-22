using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}