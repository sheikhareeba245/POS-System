using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace POS_System.Database
{
    //Manage Database Connection
    public class DatabaseHelper
    {
        private static string connectionString =
            @"Server=localhost;Database=POSSystem;
            Trusted_Connection=True;
            TrustServerCertificate=True;";
        //Open Connection 
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        // Execute Query
        public static int ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
           using (SqlConnection conn = GetConnection()) {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
        // Fetech Data
        public static DataTable FetchData(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;

            }
        }
    }
}
