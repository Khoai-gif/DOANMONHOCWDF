using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class KhoDAL
    {
        // Lấy danh sách toàn bộ kho
        public static DataTable GetAllKho()
        {
            string sql = "SELECT * FROM Kho"; // Thay 'Kho' bằng tên bảng thực tế của bạn
            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Thêm kho mới
        // Bạn hãy thay đổi tham số hàm cho khớp với số lượng cột trong bảng Kho của bạn
        public static bool Insert(string maKho, string tenKho, string diaChi, string trangThai, string? ghiChu)
        {
            string query = "INSERT INTO Kho VALUES (@maKho, @tenKho, @diaChi, @trangThai, @ghiChu)";

            SqlParameter[] param = [
                new("@maKho", maKho),
                new("@tenKho", tenKho),
                new("@diaChi", diaChi),
                new("@trangThai", trangThai),
                new("@ghiChu", (object?)ghiChu ?? DBNull.Value) // Xử lý nếu có cột để NULL
            ];

            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // Cập nhật thông tin kho
        public static bool Update(string maKho, string tenKho, string diaChi, string trangThai, string? ghiChu)
        {
            string query = @"UPDATE Kho SET 
                             TenKho = @tenKho, 
                             DiaChi = @diaChi, 
                             TrangThai = @trangThai, 
                             GhiChu = @ghiChu 
                             WHERE MaKho = @maKho";

            SqlParameter[] param = [
                new("@maKho", maKho),
                new("@tenKho", tenKho),
                new("@diaChi", diaChi),
                new("@trangThai", trangThai),
                new("@ghiChu", (object?)ghiChu ?? DBNull.Value)
            ];

            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // Xóa kho theo mã
        public static bool Delete(string maKho)
        {
            string query = "DELETE FROM Kho WHERE MaKho = @maKho";
            SqlParameter[] param = [new("@maKho", maKho)];

            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }
    }
}