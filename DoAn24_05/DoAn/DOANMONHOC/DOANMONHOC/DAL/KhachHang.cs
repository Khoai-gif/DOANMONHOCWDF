using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class KhachHangDAL
    {
        // Lấy danh sách toàn bộ khách hàng
        public static DataTable GetAllKhachHang()
        {
            try
            {
                string sql = "SELECT * FROM KhachHang";
                return DataProvider.Instance.ExecuteQuery(sql);
            }
            catch (Exception ex)
            {
                // Ném lỗi về cho BLL xử lý tiếp
                throw new Exception("Lỗi SQL (GetAllKhachHang): " + ex.Message);
            }
        }

        // Thêm khách hàng mới
        public static bool Insert(string maKH, string tenKH, DateTime ngaySinh, string sdt, string diaChi, string diUng, string ghiChu)
        {
            try
            {
                string query = "INSERT INTO KhachHang VALUES (@maKH, @tenKH, @ngaySinh, @sdt, @diaChi, @diUng, @ghiChu)";
                SqlParameter[] param = [
                    new("@maKH", maKH),
                    new("@tenKH", tenKH),
                    new("@ngaySinh", ngaySinh),
                    new("@sdt", sdt),
                    new("@diaChi", diaChi),
                    new("@diUng", diUng),
                    new("@ghiChu", ghiChu)
                ];
                return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
            }
            catch (SqlException ex)
            {
                // Bắt riêng lỗi SQL (ví dụ trùng khóa chính MaKH)
                if (ex.Number == 2627)
                    throw new Exception("Mã khách hàng này đã tồn tại!");
                throw new Exception("Lỗi Database khi thêm: " + ex.Message);
            }
        }

        // Cập nhật thông tin khách hàng
        public static bool Update(string maKH, string tenKH, DateTime ngaySinh, string sdt, string diaChi, string diUng, string ghiChu)
        {
            try
            {
                string query = "UPDATE KhachHang SET TenKH = @tenKH, NgaySinh = @ngaySinh, SoDienThoai = @sdt, DiaChi = @diaChi, DiUng = @diUng, GhiChu = @ghiChu WHERE MaKH = @maKH";
                SqlParameter[] param = [
                    new("@maKH", maKH),
                    new("@tenKH", tenKH),
                    new("@ngaySinh", ngaySinh),
                    new("@sdt", sdt),
                    new("@diaChi", diaChi),
                    new("@diUng", diUng),
                    new("@ghiChu", ghiChu)
                ];
                return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Database khi sửa: " + ex.Message);
            }
        }

        // Xóa khách hàng theo mã
        public static bool Delete(string maKH)
        {
            try
            {
                string query = "DELETE FROM KhachHang WHERE MaKH = @maKH";
                SqlParameter[] param = [new("@maKH", maKH)];
                return DataProvider.Instance.ExecuteNonQuery(query, param) > 0;
            }
            catch (SqlException ex)
            {
                // Lỗi 547 là lỗi ràng buộc khóa ngoại (ví dụ khách hàng đang có đơn thuốc, không được xóa)
                if (ex.Number == 547)
                    throw new Exception("Không thể xóa khách hàng này vì đang có dữ liệu liên quan trong hệ thống!");
                throw new Exception("Lỗi Database khi xóa: " + ex.Message);
            }
        }
        public static DataTable Search(string keyword)
        {
            try
            {
                
                string sql = "SELECT * FROM KhachHang WHERE MaKH LIKE @key OR TenKH LIKE @key OR SoDienThoai LIKE @key";
                SqlParameter[] param = [new("@key", "%" + keyword + "%")];
                return DataProvider.Instance.ExecuteQuery(sql, param);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL Tìm kiếm: " + ex.Message);
            }
        }
        public static DataTable GetKhachHangByMa(string maKH)
        {
            string sql = "SELECT * FROM KhachHang WHERE MaKH = @ma";
            return DataProvider.Instance.ExecuteQuery(sql, [new("@ma", maKH)]);
        }
    }
}