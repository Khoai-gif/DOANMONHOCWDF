using Microsoft.ML.Data;

namespace DOANMONHOC.Models
{
    public class ThongTinBanHang
    {
        public float Thang { get; set; }
        public float NhietDo { get; set; }
        public float DoAm { get; set; }
        public float ChiSoCum { get; set; }
        public float TiemChung { get; set; }
        public float SoLuongThangTruoc { get; set; }

        [ColumnName("Label")]
        public float SoLuongBan { get; set; }
    }

    public class KetQuaDuDoan
    {
        [ColumnName("Score")]
        public float SoLuongDuKien { get; set; }
    }
}