using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class HSDDAL
    {
        // Lấy tất cả dữ liệu
        public static DataTable GetAllHSD()
        {
            string sql = "SELECT * FROM ThongKeThuoc";
            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Thêm mới (Insert)
        public static bool Insert(string maThuoc, string tenThuoc, string loai, int soLuong, decimal gia, DateTime hanSuDung, string trangThai)
        {
            string query = "INSERT INTO DonThuocDaXL (MaThuoc, TenThuoc, Loai, SoLuong, Gia, HanSuDung, TrangThai) " +
                           "VALUES (@MaThuoc, @TenThuoc, @Loai, @SoLuong, @Gia, @HanSuDung, @TrangThai)";

            SqlParameter[] param = [
                new("@MaThuoc", maThuoc),
                new("@TenThuoc", tenThuoc),
                new("@Loai", loai),
                new("@SoLuong", soLuong),
                new("@Gia", gia),
                new("@HanSuDung", hanSuDung),
                new("@TrangThai", trangThai)
            ];
            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // Cập nhật (Update - bạn nên thêm hàm này)
        public static bool Update(string maThuoc, string tenThuoc, string loai, int soLuong, decimal gia, DateTime hanSuDung, string trangThai)
        {
            string query = "UPDATE DonThuocDaXL SET TenThuoc = @TenThuoc, Loai = @Loai, SoLuong = @SoLuong, " +
                           "Gia = @Gia, HanSuDung = @HanSuDung, TrangThai = @TrangThai WHERE MaThuoc = @MaThuoc";

            SqlParameter[] param = [
                new("@MaThuoc", maThuoc),
                new("@TenThuoc", tenThuoc),
                new("@Loai", loai),
                new("@SoLuong", soLuong),
                new("@Gia", gia),
                new("@HanSuDung", hanSuDung),
                new("@TrangThai", trangThai)
            ];
            return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
        }

        // Xóa (Delete)
        public static bool Delete(string maThuoc)
        {
            string query = "DELETE FROM DonThuocDaXL WHERE MaThuoc = @MaThuoc";
            return DataProvider.Instance.ExecuteNonQuery(query, [new("@MaThuoc", maThuoc)]) > 0;
        }
    }
}