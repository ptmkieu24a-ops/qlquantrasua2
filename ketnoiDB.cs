using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace qlquantrasua2
{
    internal class ketnoiDB
    {
        internal MySqlConnection getConnect()
        {
            MySqlConnection conn = new MySqlConnection();
            // Đã đổi tên database thành qlquantrasua theo đúng file .sql của bạn
            conn.ConnectionString = "Server = localhost; Database = qlquantrasua; Port = 3306; User ID = root; Password =; charset = utf8; SslMode = None;";
            return conn;
        }
    }
}
