using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class NhanVienDAL
    {
        public static DataTable GetAllNhanVien()
        {
            try
            {
                return DataProvider.Instance.ExecuteQuery("SELECT * FROM NhanVien");
            }
            catch (Exception ex) { throw new Exception("Lỗi DAL Load: " + ex.Message); }
        }

        public static bool Insert(string ma, string ten, string user, string pass, string cv, string sdt, DateTime ns, DateTime nvl, string tt, decimal luong, string dc, string email)
        {
            try
            {
                string sql = @"INSERT INTO NhanVien (MaNV, TenNV, TenDangNhap, MatKhau, ChucVu, SoDienThoai, NgaySinh, NgayVaoLam, TinhTrang, Luong, DiaChi, Email) 
                               VALUES (@ma, @ten, @user, @pass, @cv, @sdt, @ns, @nvl, @tt, @l, @dc, @email)";

                SqlParameter[] param = [
                    new("@ma", ma),
                    new("@ten", ten),
                    new("@user", user ?? (object)DBNull.Value),
                    new("@pass", pass ?? (object)DBNull.Value),
                    new("@cv", cv),
                    new("@sdt", sdt),
                    new("@ns", ns.Date),
                    new("@nvl", nvl.Date),
                    new("@tt", tt),
                    new("@l", luong),
                    new("@dc", dc),
                    new("@email", email ?? (object)DBNull.Value)
                ];
                return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
            }
            catch (Exception ex) { throw new Exception("Lỗi DAL Thêm: " + ex.Message); }
        }

        public static bool Update(string ma, string ten, string user, string pass, string cv, string sdt, DateTime ns, DateTime nvl, string tt, decimal luong, string dc, string email)
        {
            try
            {
                string sql = @"UPDATE NhanVien SET TenNV=@ten, TenDangNhap=@user, MatKhau=@pass, 
                               ChucVu=@cv, SoDienThoai=@sdt, NgaySinh=@ns, NgayVaoLam=@nvl, 
                               TinhTrang=@tt, Luong=@l, DiaChi=@dc, Email=@email WHERE MaNV=@ma";

                SqlParameter[] param = [
                    new("@ma", ma),
                    new("@ten", ten),
                    new("@user", user),
                    new("@pass", pass),
                    new("@cv", cv),
                    new("@sdt", sdt),
                    new("@ns", ns.Date),
                    new("@nvl", nvl.Date),
                    new("@tt", tt),
                    new("@l", luong),
                    new("@dc", dc),
                    new("@email", email)
                ];
                return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
            }
            catch (Exception ex) { throw new Exception("Lỗi DAL Sửa: " + ex.Message); }
        }

        public static bool Delete(string ma)
        {
            try
            {
                return DataProvider.Instance.ExecuteNonQuery("DELETE FROM NhanVien WHERE MaNV=@ma", [new SqlParameter("@ma", ma)]) > 0;
            }
            catch (Exception ex) { throw new Exception("Lỗi DAL Xóa: " + ex.Message); }
        }

        public static DataTable Search(string key)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNV LIKE @key OR TenNV LIKE @key OR SoDienThoai LIKE @key";
            return DataProvider.Instance.ExecuteQuery(sql, [new SqlParameter("@key", "%" + key + "%")]);
        }

        // BỔ SUNG CÁC HÀM CÒN THIẾU DƯỚI ĐÂY
        public static DataTable GetByChucVu(string cv)
        {
            string sql = "SELECT * FROM NhanVien WHERE ChucVu = @cv";
            return DataProvider.Instance.ExecuteQuery(sql, [new SqlParameter("@cv", cv)]);
        }

        public static DataTable GetByUser(string user)
        {
            string sql = "SELECT * FROM NhanVien WHERE TenDangNhap = @user";
            return DataProvider.Instance.ExecuteQuery(sql, [new SqlParameter("@user", user)]);
        }

        public static bool CapNhatMatKhau(string maNV, string hash)
        {
            string sql = "UPDATE NhanVien SET MatKhau = @hash WHERE MaNV = @ma";
            return DataProvider.Instance.ExecuteNonQuery(sql, [new("@hash", hash), new("@ma", maNV)]) > 0;
        }
        public static DataTable GetByEmail(string email)
        {
            string sql = "SELECT * FROM NhanVien WHERE Email = @email";
            return DataProvider.Instance.ExecuteQuery(sql, [new Microsoft.Data.SqlClient.SqlParameter("@email", email)]);
        }
    }
}