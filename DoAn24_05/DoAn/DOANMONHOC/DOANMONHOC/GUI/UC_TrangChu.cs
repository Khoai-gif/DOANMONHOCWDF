using ClosedXML.Excel;
using DOANMONHOC.BLL;
using DOANMONHOC.DAL;
using DOANMONHOC.GUI;
using DOANMONHOC.Models;
using Sunny.UI;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC
{
    public partial class UC_TrangChu : UserControl
    {
        private readonly DonThuocBLL DonThuocBll = new();
        private readonly Color _buttonChartNormalColor = Color.FromArgb(100, 149, 237);
        private readonly Color _buttonChartHoverColor = Color.FromArgb(135, 206, 250);
        private readonly Color _buttonExcelNormalColor = Color.FromArgb(34, 177, 76);
        private readonly Color _buttonExcelHoverColor = Color.FromArgb(50, 200, 100);

        public UC_TrangChu()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadDashboard();
            this.Load += async (s, e) => await InitializeDataAsync();
            this.Load += (s, e) => ApplyButtonStyles();
        }

        private void ApplyButtonStyles()
        {
            // Thêm hiệu ứng hover cho các nút
            Button[] chartButtons = { BtnBD1, BtnBD2, BtnBD3, BtnBD4 };
            foreach (var btn in chartButtons)
            {
                btn.Cursor = Cursors.Hand;
                btn.MouseEnter += (s, e) => btn.BackColor = _buttonChartHoverColor;
                btn.MouseLeave += (s, e) => btn.BackColor = _buttonChartNormalColor;
            }

            // Thêm hiệu ứng hover cho nút Excel
            BtnExcel.Cursor = Cursors.Hand;
            BtnExcel.MouseEnter += (s, e) => BtnExcel.BackColor = _buttonExcelHoverColor;
            BtnExcel.MouseLeave += (s, e) => BtnExcel.BackColor = _buttonExcelNormalColor;

            // Thêm hiệu ứng hover cho nút Cài đặt tài khoản
            BtnCaiDatTaiKhoan.Cursor = Cursors.Hand;
            BtnCaiDatTaiKhoan.MouseEnter += (s, e) => BtnCaiDatTaiKhoan.BackColor = Color.FromArgb(100, 149, 237);
            BtnCaiDatTaiKhoan.MouseLeave += (s, e) => BtnCaiDatTaiKhoan.BackColor = Color.FromArgb(70, 130, 180);
        }

        private static void LoadUCIntoPanel(Panel targetPanel, UserControl uc)
        {
            targetPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            targetPanel.Controls.Add(uc);
            uc.BringToFront();
        }

        private void LoadDashboard()
        {
            LoadUCIntoPanel(PnlHSD, new UC_HSD());
            LoadUCIntoPanel(PnlTB, new UC_TB());
        }

        public UC_TrangChu(string tenNV) : this()
        {
            LblUser.Text = !string.IsNullOrEmpty(tenNV) ? "Xin chào, " + tenNV : "Xin chào, Nhân viên";
            PhanQuyen();
        }

        private async Task InitializeDataAsync()
        {
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                DataTable dt = await Task.Run(() => DonThuocBll.GetList());

                if (dt != null && dt.Rows.Count > 0)
                {
                    DgvDonThuoc.DataSource = dt;
                    DgvDonThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                else
                {
                    this.DgvDonThuoc.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hệ thống gặp sự cố: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Xử lý Tài Khoản
        private void BtnCaiDatTaiKhoan_Click(object sender, EventArgs e)
        {
            PnlCaiDat.Visible = !PnlCaiDat.Visible;
            if (PnlCaiDat.Visible)
            {
                PnlCaiDat.BringToFront();
                TxtTenMoi.Focus();
            }
        }

        private void BtnHuyBo_Click(object? sender, EventArgs? e)
        {
            PnlCaiDat.Visible = false;
            TxtTenMoi.Clear();
            TxtMatKhauMoi.Clear();
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenMoi.Text) || string.IsNullOrWhiteSpace(TxtMatKhauMoi.Text))
            {
                UIMessageTip.ShowWarning("Vui lòng điền đủ thông tin!");
                return;
            }

            try
            {
                UIMessageBox.ShowInfo("Cập nhật thông tin tài khoản thành công!");
                LblUser.Text = "Xin chào, " + TxtTenMoi.Text;
                BtnHuyBo_Click(null, null);
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError("Thất bại: " + ex.Message);
            }
        }
        #endregion

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            if (DgvDonThuoc.Rows.Count == 0)
            {
                UIMessageBox.ShowWarning("Không có dữ liệu để xuất!");
                return;
            }

            using SaveFileDialog sfd = new();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = $"DanhSachDonThuoc_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            sfd.Title = "Chọn nơi lưu file Excel";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("DonThuoc");

                        for (int i = 0; i < DgvDonThuoc.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = DgvDonThuoc.Columns[i].HeaderText;
                            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                            worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
                        }

                        for (int i = 0; i < DgvDonThuoc.Rows.Count; i++)
                        {
                            for (int j = 0; j < DgvDonThuoc.Columns.Count; j++)
                            {
                                var cellValue = DgvDonThuoc.Rows[i].Cells[j].Value;
                                worksheet.Cell(i + 2, j + 1).Value = cellValue?.ToString() ?? "";
                            }
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    UIMessageBox.ShowSuccess($"Xuất file thành công!\nĐường dẫn: {sfd.FileName}");
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError("Lỗi khi lưu file: " + ex.Message);
                }
            }
        }

        private void BtnBD1_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            UC_AIVEBIEUDO ucAI = new UC_AIVEBIEUDO();
            ucAI.Dock = DockStyle.Fill;
            this.Controls.Add(ucAI);
            ucAI.BringToFront();
            UIMessageTip.ShowOk("Đã kết nối với trợ lý AI!");
        }

        private void BtnBD2_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            UC_AIVEBIEUDO ucAI = new UC_AIVEBIEUDO();
            ucAI.Dock = DockStyle.Fill;
            this.Controls.Add(ucAI);
            ucAI.BringToFront();
            UIMessageTip.ShowOk("Đã kết nối với trợ lý AI!");
        }

        private void BtnBD3_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            UC_AIVEBIEUDO ucAI = new UC_AIVEBIEUDO();
            ucAI.Dock = DockStyle.Fill;
            this.Controls.Add(ucAI);
            ucAI.BringToFront();
            UIMessageTip.ShowOk("Đã kết nối với trợ lý AI!");
        }

        private void BtnBD4_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            UC_AIVEBIEUDO ucAI = new UC_AIVEBIEUDO();
            ucAI.Dock = DockStyle.Fill;
            this.Controls.Add(ucAI);
            ucAI.BringToFront();
            UIMessageTip.ShowOk("Đã kết nối với trợ lý AI!");
        }

        private void PhanQuyen()
        {
            if (UserSession.Quyen == "Nhân viên")
            {
                BtnExcel.Visible = false;
                BtnCaiDatTaiKhoan.Visible = false;
            }
        }

        
    }
}