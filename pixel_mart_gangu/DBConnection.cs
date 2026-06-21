using MySql.Data.MySqlClient;

namespace Return_Management
{
    class DBConnection
    {
        public static string connectionString =
            "server=172.19.42.211;" +
            "port=3307;" +
            "database=pixelmart_db;" +
            "uid=pixeluser;" +
            "pwd=1234;";

        public static MySqlConnection con =
            new MySqlConnection(connectionString);
    }
}