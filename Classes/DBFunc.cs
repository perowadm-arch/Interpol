using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interpol.Classes
{
    internal class DBFunc
    {
        static DBConnection database = new DBConnection();

        public static DataTable Select(string sql, params SqlParameter[] parameters)
        {
            database.openConn();

            var cmd = new SqlCommand(sql, database.getConn());
            cmd.Parameters.AddRange(parameters);

            var table = new DataTable();
            new SqlDataAdapter(cmd).Fill(table);
            return table;
        }

        public static void UpdInsDel(string sql, params SqlParameter[] parameters)
        {
            database.openConn();

            var cmd = new SqlCommand(sql, database.getConn());
            cmd.Parameters.AddRange(parameters);

            cmd.ExecuteNonQuery();
        }

    }
}
