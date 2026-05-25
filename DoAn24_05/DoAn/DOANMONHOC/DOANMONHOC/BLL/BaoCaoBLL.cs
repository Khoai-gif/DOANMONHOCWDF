using DOANMONHOC.DAL;
using System;
using System.Data;

namespace DOANMONHOC.BLL
{
    public class BaoCaoBLL
    {
        public static DataTable GetList() => BaoCaoDAL.GetAll();

        // 1. Hàm Thêm
        public static bool Them(string ma, string ten, string loai, string nguoi, string tt, string nd, decimal dt, int slt, int slk)
        {
            try
            {
                // Kiểm tra trống
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã báo cáo không được để trống!");
                if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên báo cáo không được để trống!");

              
                if (slt < 0) throw new Exception("Số lượng thuốc không thể là số âm!");
                if (slk < 0) throw new Exception("Số lượng khách không thể là số âm!");

                return BaoCaoDAL.Insert(ma, ten, loai, nguoi, tt, nd, dt, slt, slk);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 2. Hàm Sửa
        public static bool Sua(string ma, string ten, string loai, string nguoi, string tt, string nd, decimal dt, int slt, int slk)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã báo cáo không hợp lệ!");

               
                if (slt < 0 || slk < 0) throw new Exception("Số lượng thuốc và khách hàng phải từ 0 trở lên!");

                return BaoCaoDAL.Update(ma, ten, loai, nguoi, tt, nd, dt, slt, slk);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool Xoa(string ma) => BaoCaoDAL.Delete(ma);

        public static DataTable TimKiem(string key) => BaoCaoDAL.Search(key);
    }
}