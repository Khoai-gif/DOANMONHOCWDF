using System.Collections.Generic;

namespace DOANMONHOC.Models
{
    public class ThungCarton
    {
        public string? TenThung { get; set; }
        public float TheTichToiDa { get; set; }
        public float TheTichDaDung { get; set; }

        // Danh sách các hộp thuốc đang nằm trong thùng này
        public List<MonHangDTO> DanhSachThuocBenTrong { get; set; } = new List<MonHangDTO>();
    }
}