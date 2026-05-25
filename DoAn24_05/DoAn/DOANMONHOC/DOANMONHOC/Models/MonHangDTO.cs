namespace DOANMONHOC.Models
{
    // Đại diện cho 1 hộp thuốc
    public class MonHangDTO
    {
        public string? MaThuoc { get; set; }
        public string? TenThuoc { get; set; }
        public float TheTich { get; set; } // Thể tích chiếm dụng (cm3)
    }
}