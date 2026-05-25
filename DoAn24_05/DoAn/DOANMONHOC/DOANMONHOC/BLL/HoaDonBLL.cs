using DOANMONHOC.DAL;
using DOANMONHOC.Models;
using System.Data;

namespace DOANMONHOC.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal = new HoaDonDAL();

        public DataTable LayDanhSachThuoc()
        {
            return dal.LayDanhSachThuoc();
        }
    }
}