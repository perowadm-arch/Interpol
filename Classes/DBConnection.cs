using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Interpol.Classes
{
    class DBConnection
    {
        static string connectionString =
             "Server=localhost\\SQLEXPRESS;" +
             "Database=Interpol;" +
             "Integrated Security=True;" +
             "Encrypt=True;" +
             "TrustServerCertificate=True;";

        SqlConnection sqlConnection = new SqlConnection(connectionString);

        public void openConn()
        {
            if(sqlConnection.State == System.Data.ConnectionState.Closed)
            {
              sqlConnection.Open();
            }
        }

        public void closeConn()
        {
            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public SqlConnection getConn()
        {
            return sqlConnection;
        }

    }


}
