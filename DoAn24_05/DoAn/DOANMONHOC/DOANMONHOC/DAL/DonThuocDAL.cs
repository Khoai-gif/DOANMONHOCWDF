using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class DonThuocDAL
    {
        private readonly DataProvider db = DataProvider.Instance;

        public DataTable GetAllDonThuoc()
        {
            string sql = "SELECT * FROM Thuoc";
            return db.ExecuteQuery(sql);
        }

        public DataTable TimKiem(string keyword)
        {
            string sql = "SELECT * FROM Thuoc WHERE MaThuoc LIKE @kw OR TenThuoc LIKE @kw";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new("@kw", $"%{keyword.Trim()}%")
            };
            return db.ExecuteQuery(sql, parameters);
        }

        // ✅ Kiểm tra mã thuốc đã tồn tại chưa (dùng LTRIM/RTRIM để chống CHAR trailing spaces)
        private bool IsMaThuocTonTai(string ma)
        {
            string sql = "SELECT COUNT(*) FROM Thuoc WHERE LTRIM(RTRIM(MaThuoc)) = @ma";
            SqlParameter[] parameters = new SqlParameter[] { new("@ma", ma.Trim()) };
            object result = db.ExecuteScalar(sql, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool Insert(string ma, string ten, string thanhPhan, string hamLuong, string dvt,
                           string theTich, decimal gia, string loai, string cachDung,
                           string doiTuong, string maVach)
        {
            // ✅ Kiểm tra trùng TRƯỚC khi INSERT — tránh lỗi PK do CHAR trailing spaces
            if (IsMaThuocTonTai(ma))
                throw new Exception($"Mã thuốc '{ma.Trim()}' đã tồn tại! Vui lòng nhập mã khác.");

            try
            {
                string sql = "INSERT INTO Thuoc (MaThuoc, TenThuoc, ThanhPhan, HamLuong, DonViTinh, TheTich, GiaBan, MaLoai, CachDung, DoiTuongSuDung, MaVach) " +
                             "VALUES (@ma, @ten, @tp, @hl, @dvt, @tt, @gia, @loai, @cd, @dt, @mv)";

                SqlParameter[] parameters = new SqlParameter[] {
                    new("@ma",   ma.Trim()),
                    new("@ten",  ten),
                    new("@tp",   thanhPhan),
                    new("@hl",   hamLuong),
                    new("@dvt",  dvt),
                    new("@tt",   theTich),
                    new("@gia",  gia),
                    new("@loai", loai),
                    new("@cd",   cachDung),
                    new("@dt",   doiTuong),
                    new("@mv",   maVach)
                };

                return db.ExecuteNonQuery(sql, parameters) > 0;
            }
            catch (SqlException ex)
            {
                // Giữ lại phòng trường hợp race condition (2 user insert cùng lúc)
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception($"Mã thuốc '{ma.Trim()}' đã tồn tại trong Database!");
                throw new Exception("Lỗi SQL khi thêm: " + ex.Message);
            }
        }

        public bool Update(string ma, string ten, string thanhPhan, string hamLuong, string dvt,
                           string theTich, decimal gia, string loai, string cachDung,
                           string doiTuong, string maVach)
        {
            string sql = "UPDATE Thuoc SET TenThuoc=@ten, ThanhPhan=@tp, HamLuong=@hl, DonViTinh=@dvt, TheTich=@tt, " +
                         "GiaBan=@gia, MaLoai=@loai, CachDung=@cd, DoiTuongSuDung=@dt, MaVach=@mv " +
                         "WHERE LTRIM(RTRIM(MaThuoc)) = @ma";

            SqlParameter[] parameters = new SqlParameter[] {
                new("@ma",   ma.Trim()),
                new("@ten",  ten),
                new("@tp",   thanhPhan),
                new("@hl",   hamLuong),
                new("@dvt",  dvt),
                new("@tt",   theTich),
                new("@gia",  gia),
                new("@loai", loai),
                new("@cd",   cachDung),
                new("@dt",   doiTuong),
                new("@mv",   maVach)
            };

            return db.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool Delete(string ma)
        {
            // ✅ Dùng parameterized query thay vì string.Format để tránh SQL Injection
            string sql = "DELETE FROM Thuoc WHERE LTRIM(RTRIM(MaThuoc)) = @ma";
            SqlParameter[] parameters = new SqlParameter[] { new("@ma", ma.Trim()) };
            try
            {
                return db.ExecuteNonQuery(sql, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Không thể xóa thuốc này (có thể đang dùng trong hóa đơn)!\nChi tiết: " + ex.Message);
            }
        }
    }
}
