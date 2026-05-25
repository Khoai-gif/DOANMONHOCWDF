using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class TBDAL
    {
        // 1. Lấy tất cả dữ liệu thông báo
        public static DataTable GetAll()
        {
            string sql = "SELECT * FROM ThongBao";
            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // 2. Thêm mới
        public static bool Insert(int maTB, string noiDung)
        {
            // Lưu ý: Nếu MaTB là cột tự tăng (Identity), bạn nên bỏ MaTB ra khỏi lệnh INSERT
            string query = "INSERT INTO ThongBao (MaTB, NoiDung) VALUES (@MaTB, @NoiDung)";

            SqlParameter[] param = [
                new("@MaTB", maTB),
                new("@NoiDung", noiDung)
            ];
            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // 3. Cập nhật
        public static bool Update(int maTB, string noiDung)
        {
            string query = "UPDATE ThongBao SET NoiDung = @NoiDung WHERE MaTB = @MaTB";

            SqlParameter[] param = [
                new("@MaTB", maTB),
                new("@NoiDung", noiDung)
            ];
            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // 4. Xóa
        public static bool Delete(int maTB)
        {
            string query = "DELETE FROM ThongBao WHERE MaTB = @MaTB";
            SqlParameter[] param = [
                new("@MaTB", maTB)
            ];
            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }
    }
}