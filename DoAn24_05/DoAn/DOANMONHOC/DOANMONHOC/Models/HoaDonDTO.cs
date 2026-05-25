using System;
using System.Collections.Generic;
using System.Text;

namespace DOANMONHOC.Models
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public string? MaKH { get; set; }
        public string? MaNV { get; set; }
        public DateTime NgayBan { get; set; }
        public decimal TongTien { get; set; }
        public string? TrangThai { get; set; }
    }
}