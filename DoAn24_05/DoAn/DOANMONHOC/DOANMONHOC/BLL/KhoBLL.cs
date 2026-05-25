using System.Data;
using DOANMONHOC.DAL;

namespace DOANMONHOC.BLL
{
    public class KhoBLL // PHẢI CÓ public
    {
        public static DataTable GetList() // PHẢI CÓ public
        {
            // Nếu bạn muốn dùng static ở DAL thì gọi như sau:
            return KhoDAL.GetAllKho();
        }
    }
}