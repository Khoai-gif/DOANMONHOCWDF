using DOANMONHOC.DAL;
using System;
using System.Data;
using BCrypt.Net;

namespace DOANMONHOC.BLL
{
    public class NhanVienBLL
    {

        public static DataTable GetList() => NhanVienDAL.GetAllNhanVien();
        public static DataTable GetByUser(string user)
        {
            return NhanVienDAL.GetByUser(user);
        }
        // THÊM THAM SỐ EMAIL VÀO ĐÂY
        public static bool Them(string ma, string ten, string user, string pass, string cv, string sdt, DateTime ns, DateTime nvl, string tt, decimal luong, string dc, string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã nhân viên trống!");
                if (string.IsNullOrWhiteSpace(pass)) throw new Exception("Mật khẩu trống!");

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(pass);
                // TRUYỀN ĐỦ THAM SỐ XUỐNG DAL
                return NhanVienDAL.Insert(ma, ten, user, passwordHash, cv, sdt, ns, nvl, tt, luong, dc, email);
            }
            catch (Exception) { throw; }
        }

        // THÊM THAM SỐ EMAIL VÀO ĐÂY
        public static bool Sua(string ma, string ten, string user, string pass, string cv, string sdt, DateTime ns, DateTime nvl, string tt, decimal luong, string dc, string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã nhân viên trống!");

                string finalPass = pass;
                if (!string.IsNullOrWhiteSpace(pass) && pass.Length < 30)
                {
                    finalPass = BCrypt.Net.BCrypt.HashPassword(pass);
                }

                // TRUYỀN ĐỦ THAM SỐ XUỐNG DAL
                return NhanVienDAL.Update(ma, ten, user, finalPass, cv, sdt, ns, nvl, tt, luong, dc, email);
            }
            catch (Exception) { throw; }
        }

        public static bool Xoa(string ma) => NhanVienDAL.Delete(ma);

        public static DataTable TimKiem(string key) => NhanVienDAL.Search(key);

        public static DataTable LocChucVu(string cv)
        {
            if (string.IsNullOrEmpty(cv) || cv == "Tất cả") return GetList();
            return NhanVienDAL.GetByChucVu(cv);
        }

        public static bool KiemTraDangNhap(string user, string passInput)
        {
            try
            {
                DataTable dt = NhanVienDAL.GetByUser(user);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string hashInDB = dt.Rows[0]["MatKhau"]?.ToString() ?? "";
                    return BCrypt.Net.BCrypt.Verify(passInput, hashInDB);
                }
                return false;
            }
            catch (Exception) { return false; }
        }

        public static void MaHoaTatCaMatKhau()
        {
            DataTable dt = NhanVienDAL.GetAllNhanVien();
            foreach (DataRow row in dt.Rows)
            {
                string maNV = row["MaNV"]?.ToString() ?? "";
                string pass = row["MatKhau"]?.ToString() ?? "";

                if (!pass.StartsWith("$2"))
                {
                    string hash = BCrypt.Net.BCrypt.HashPassword(pass);
                    NhanVienDAL.CapNhatMatKhau(maNV, hash);
                }
            }
        }
    }
}