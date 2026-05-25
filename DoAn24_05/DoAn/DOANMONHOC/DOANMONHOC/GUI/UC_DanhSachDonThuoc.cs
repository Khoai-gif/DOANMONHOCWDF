using System;
using System.Data;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_DanhSachDonThuoc : UserControl
    {
        public event Action<string>? DgvDonThuocSelected;

        public UC_DanhSachDonThuoc()
        {
            InitializeComponent();

            DvgDonThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DvgDonThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DvgDonThuoc.MultiSelect = false;
            DvgDonThuoc.ReadOnly = true;

            DvgDonThuoc.CellClick += DvgDonThuoc_CellClick;
        }

        public void HienThiDuLieuNhanDien(DataTable dt)
        {
            DvgDonThuoc.DataSource = dt;
        }

        private void DvgDonThuoc_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                string maThuoc = DvgDonThuoc.Rows[e.RowIndex]
                    .Cells["MaThuoc"].Value?.ToString() ?? "";
                DgvDonThuocSelected?.Invoke(maThuoc);
            }
            catch { }
        }
    }
}