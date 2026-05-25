using System.Data;
using DOANMONHOC.DAL;

namespace DOANMONHOC.BLL
{
    public class KhachHangBLL
    {
        // Lấy danh sách
        public static DataTable GetList()
        {
            return KhachHangDAL.GetAllKhachHang();
        }

        // Thêm mới
        public static bool Them(string ma, string ten, DateTime ns, string sdt, string dc, string du, string gc)
        {
            return KhachHangDAL.Insert(ma, ten, ns, sdt, dc, du, gc);
        }

        // Cập nhật
        public static bool Sua(string ma, string ten, DateTime ns, string sdt, string dc, string du, string gc)
        {
            return KhachHangDAL.Update(ma, ten, ns, sdt, dc, du, gc);
        }

        // Xóa
        public static bool Xoa(string ma)
        {
            return KhachHangDAL.Delete(ma);
        }
        // Tìm kiếm 
        public static DataTable TimKiem(string keyword)
        {
            try
            {
                return KhachHangDAL.Search(keyword);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static DataTable LayThongTinDeIn(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH)) throw new Exception("Vui lòng chọn khách hàng cần in!");
            return KhachHangDAL.GetKhachHangByMa(maKH);
        }

        internal static bool Sua(string text1, string text2, string text3, DateTime value, string text4, string text5, string text6)
        {
            throw new NotImplementedException();
        }

        internal static bool Them(string text1, string text2, string text3, DateTime value, string text4, string text5, string text6)
        {
            throw new NotImplementedException();
        }
    }
}