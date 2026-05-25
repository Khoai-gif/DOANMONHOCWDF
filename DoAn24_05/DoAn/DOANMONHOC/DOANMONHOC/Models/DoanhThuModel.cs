using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace DOANMONHOC.Models
{
    public class DoanhThuModel
    {
        // Thêm một Constructor trống để cho phép khởi tạo không tham số
        public DoanhThuModel() { }

        // Constructor hiện tại của bạn (nếu muốn giữ lại)
        public DoanhThuModel(int thang, decimal doanhThu)
        {
            Thang = thang;
            DoanhThu = doanhThu;
        }

        public int Thang { get; set; }
        public decimal DoanhThu { get; set; }
        public double DoAccess { get; internal set; }
    }
}