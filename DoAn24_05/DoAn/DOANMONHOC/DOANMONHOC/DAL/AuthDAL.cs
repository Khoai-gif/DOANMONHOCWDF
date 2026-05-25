using DOANMONHOC.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class AuthDAL
    {
        // SỬA Ở ĐÂY: Không dùng new(), phải dùng DataProvider.Instance
        private readonly DataProvider _db = DataProvider.Instance;

        public bool CheckLogin(User user)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE TenDangNhap = @Username AND MatKhau = @Password";

            SqlParameter[] parameters =
            [
                new("@Username", user.Username),
                new("@Password", user.Password)
            ];

            object? result = _db.ExecuteScalar(sql, parameters);

            // Kiểm tra result != null và khác DBNull trước khi convert
            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        public DataTable GetAccountByUsername(string username)
        {
            string sql = "SELECT * FROM NhanVien WHERE TenDangNhap = @Username";

            SqlParameter[] parameters =
            [
                new("@Username", username)
            ];

            return _db.ExecuteQuery(sql, parameters);
        }
    }
}