using System.Data;
using Microsoft.Data.SqlClient;

namespace DOANMONHOC.DAL
{
    public class HoaDonDAL
    {
        string connStr =
@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True"; public DataTable LayDanhSachThuoc()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                SELECT MaThuoc, TenThuoc
                FROM Thuoc";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.Fill(dt);
            }

            return dt;
        }
    }
}