using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class Thuoc
    {
        DataProvider db = DataProvider.Instance;

        // 1. Lấy toàn bộ danh sách thuốc
        public DataTable GetAllThuoc()
        {
            string sql = "SELECT [MaThuoc], [TenThuoc], [ThanhPhan], [HamLuong], [DonViTinh], [GiaBan], [CachDung], [MaLoai], [DoiTuongSuDung], [MaVach] FROM [Thuoc]";
            return db.ExecuteQuery(sql);
        }

        // 2. Tìm kiếm thuốc theo từ khóa (Ma, Ten, MaVach)
        public DataTable SearchThuoc(string keyword)
        {
            string sql = string.Format(
                "SELECT MaThuoc, TenThuoc, ThanhPhan, HamLuong, DonViTinh, GiaBan, CachDung, MaLoai, DoiTuongSuDung, MaVach FROM Thuoc " +
                "WHERE MaThuoc LIKE '%{0}%' OR TenThuoc LIKE N'%{0}%' OR MaVach LIKE '%{0}%'", keyword);
            return db.ExecuteQuery(sql);
        }

        // 3. Lấy danh sách loại thuốc cho ComboBox
        public DataTable GetLoaiThuoc()
        {
            return db.ExecuteQuery("SELECT * FROM LoaiThuoc");
        }

        // 4. Lấy hình ảnh của một mã thuốc cụ thể
        public DataTable GetHinhAnhByMaThuoc(string maThuoc)
        {
            return db.ExecuteQuery($"SELECT DuongDanAnh FROM HinhAnhThuoc WHERE MaThuoc = '{maThuoc}'");
        }

        // 5. Lưu thông tin ảnh mới vào DB
        public void InsertHinhAnh(string maThuoc, string fileName)
        {
            string sql = $"INSERT INTO HinhAnhThuoc(MaThuoc, DuongDanAnh) VALUES('{maThuoc}', N'{fileName}')";
            db.ExecuteNonQuery(sql);
        }
    }
}