using System;
using System.Data;
using DOANMONHOC.DAL;

namespace DOANMONHOC.BLL
{
    public class CaLamViecBLL
    {
        // 1. Lấy toàn bộ danh sách ca làm việc
        public static DataTable GetList()
        {
            try
            {
                return CaLamViecDAL.GetAllCaLamViec();
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 2. Thêm ca làm việc mới
        public static bool Them(string ma, string ten, TimeSpan bd, TimeSpan kt, string tt, string loai, string dk, int maxNV, string ts, DateTime ngay)
        {
            try
            {
                // Kiểm tra nghiệp vụ
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã ca không được để trống!");
                if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên ca không được để trống!");
                if (maxNV <= 0) throw new Exception("Số nhân viên tối đa phải lớn hơn 0!");

                // Giờ kết thúc phải khác giờ bắt đầu (trừ ca đêm đặc biệt)
                if (bd == kt) throw new Exception("Giờ bắt đầu và kết thúc không được trùng nhau!");

                return CaLamViecDAL.Insert(ma, ten, bd, kt, tt, loai, dk, maxNV, ts, ngay);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 3. Cập nhật thông tin ca làm việc
        public static bool Sua(string ma, string ten, TimeSpan bd, TimeSpan kt, string tt, string loai, string dk, int maxNV, string ts, DateTime ngay)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã ca không hợp lệ!");
                if (maxNV <= 0) throw new Exception("Số nhân viên tối đa phải lớn hơn 0!");

                return CaLamViecDAL.Update(ma, ten, bd, kt, tt, loai, dk, maxNV, ts, ngay);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 4. Xóa ca làm việc
        public static bool Xoa(string ma)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã ca không được để trống!");
                return CaLamViecDAL.Delete(ma);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 5. Tìm kiếm theo Mã hoặc Tên ca
        public static DataTable TimKiem(string key)
        {
            try
            {
                return CaLamViecDAL.Search(key);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}