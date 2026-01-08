using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ButceYonetimOtomasyon.DataAcsess
{
    internal class SqlHelper
    {
        // BURAYA DİKKAT: Kopyaladığın adresi tırnak içine yapıştır!
        private static string connectionString = @"Server=Raseem\SQLEXPRESS;Database=DbButceOtomasyon;Trusted_Connection=True;";

        // Bağlantı nesnesi üreten metot
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Veri okumak için (SELECT işlemleri)
        public static DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }

}
