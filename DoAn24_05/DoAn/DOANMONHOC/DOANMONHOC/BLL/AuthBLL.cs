using DOANMONHOC.DAL;
using DOANMONHOC.Models;
using System.Data;

namespace DOANMONHOC.BLL
{
    public class AuthBLL
    {
        // Khai báo dal là static để dùng chung trong class
        private static readonly AuthDAL dal = new();

        public AuthBLL() { }

        public static bool Login(string username, string password)
        {
            return NhanVienBLL.KiemTraDangNhap(username, password);
        }
        public static bool CheckLogin(User user)
        {
            // Kiểm tra nghiệp vụ (ví dụ: username không được trống)
            if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
                return false;

            // Gọi DAL thực hiện
            return dal.CheckLogin(user);
        }
        // Trong AuthBLL.cs
        public static DataTable GetUserInfo(string username)
        {
            // BLL gọi DAL, không để GUI gọi DAL
            AuthDAL authDal = new();
            return authDal.GetAccountByUsername(username);
        }
        // Trong BLL/ThuocBLL.cs

    }
}