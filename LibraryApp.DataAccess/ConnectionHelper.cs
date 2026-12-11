using System.Configuration;

namespace LibraryApp.DataAccess
{
    public class ConnectionHelper
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager
                .ConnectionStrings["LibraryDB"]
                .ConnectionString;
        }
    }
}