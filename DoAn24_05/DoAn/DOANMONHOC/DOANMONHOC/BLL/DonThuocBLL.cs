using System.Data;
using DOANMONHOC.DAL;
using System;

namespace DOANMONHOC.BLL
{
    public class DonThuocBLL
    {
        // Khởi tạo đối tượng DAL để gọi các hàm xử lý Database
        DonThuocDAL dal = new DonThuocDAL();

        // 1. Lấy danh sách thuốc
        public DataTable GetList()
        {
            return dal.GetAllDonThuoc();
        }

        // 2. Hàm Thêm Thuốc (Có xử lý logic kiểm tra rỗng)
        public bool Them(string ma, string ten, string tp, string hl, string dvt, string tt, decimal gia, string loai, string cd, string dt, string mv)
        {
            if (string.IsNullOrWhiteSpace(ma)) throw new Exception("Mã thuốc không được để trống!");
            if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên thuốc không được để trống!");

            return dal.Insert(ma, ten, tp, hl, dvt, tt, gia, loai, cd, dt, mv);
        }

        // 3. Hàm Sửa Thuốc
        public bool Sua(string ma, string ten, string tp, string hl, string dvt, string tt, decimal gia, string loai, string cd, string dt, string mv)
        {
            return dal.Update(ma, ten, tp, hl, dvt, tt, gia, loai, cd, dt, mv);
        }

        // 4. Hàm Xóa Thuốc
        public bool Xoa(string ma)
        {
            if (string.IsNullOrWhiteSpace(ma)) return false;
            return dal.Delete(ma);
        }

        // 5. Hàm Tìm Kiếm
        public DataTable TimKiem(string keyword)
        {
            return dal.TimKiem(keyword);
        }
    }
}