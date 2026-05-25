using System;
using System.Collections.Generic;
using System.Linq;
using DOANMONHOC.Models; // Đổi lại Namespace DTO/Models cho đúng project của m

namespace DOANMONHOC.BLL
{
    public class DongGoiBLL
    {
        // Hàm chạy thuật toán FFD (First Fit Decreasing)
        public List<ThungCarton> ToiUuDongGoi(List<MonHangDTO> danhSachSanPham)
        {
            var danhSachThung = new List<ThungCarton>();

            // THIẾT LẬP: Thể tích tối đa của 1 thùng chuẩn (Ví dụ: 1000 cm3)
            // M có thể đổi con số này cho phù hợp với hộp thuốc ngoài đời
            float theTichMotThung = 1000f;

            // BƯỚC 1: Sắp xếp các hộp thuốc theo thể tích GIẢM DẦN (Decreasing)
            // Hộp bự nhét trước, hộp nhỏ chèn vào các khe hở sau
            var dsSapXep = danhSachSanPham.OrderByDescending(x => x.TheTich).ToList();

            // BƯỚC 2: Duyệt từng sản phẩm để nhét vào thùng (First Fit)
            foreach (var sp in dsSapXep)
            {
                bool daXepVaoThung = false;

                // Tìm xem có thùng nào đang mở mà còn đủ chỗ trống không
                foreach (var thung in danhSachThung)
                {
                    if (thung.TheTichDaDung + sp.TheTich <= thung.TheTichToiDa)
                    {
                        thung.DanhSachThuocBenTrong.Add(sp);
                        thung.TheTichDaDung += sp.TheTich;
                        daXepVaoThung = true;
                        break; // Nhét xong thì dừng, chuyển sang món tiếp theo
                    }
                }

                // BƯỚC 3: Nếu tất cả các thùng đều đầy, thì khui thùng mới
                if (!daXepVaoThung)
                {
                    var thungMoi = new ThungCarton
                    {
                        TenThung = "Thùng số " + (danhSachThung.Count + 1),
                        TheTichToiDa = theTichMotThung,
                        TheTichDaDung = sp.TheTich,
                        DanhSachThuocBenTrong = new List<MonHangDTO> { sp }
                    };
                    danhSachThung.Add(thungMoi);
                }
            }

            return danhSachThung;
        }
    }
}