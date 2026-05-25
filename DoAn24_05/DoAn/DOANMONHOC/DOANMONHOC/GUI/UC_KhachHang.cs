#nullable disable

using ClosedXML.Excel;
using DOANMONHOC.BLL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;

namespace DOANMONHOC
{
    public partial class UC_KhachHang : UserControl
    {
        // Biến cờ phân biệt hành động hiện tại: "Default", "Them", hoặc "SuaXoa"
        private string actionState = "Default";

        public UC_KhachHang()
        {
            InitializeComponent();
            try
            {
                this.Load += async (s, e) =>
                {
                    await LoadDataAsync();
                    SetState("Default");
                };

                // Đăng ký các sự kiện điều khiển Trạng thái (State) giao diện
                btnThem.Click += (s, e) => SetState("Them");
                btnSua.Click += (s, e) => btnSua_Click(s!, e!);
                btnHuy.Click += (s, e) => btnHuy_Click(s!, e!);

                btnLuu.Click += btnLuu_Click;
                btnXoa.Click += btnXoa_Click;
                btnXuatExcel.Click += btnXuatExcel_Click;
                btnIn.Click += btnIn_Click;
                DvgKhachHang.CellClick += DvgKhachHang_CellClick;

                txtTimKiem.TextChanged += async (s, e) =>
                {
                    string keyword = txtTimKiem.Text.Trim();
                    if (keyword == "🔍Tìm kiếm") return;
                    try
                    {
                        DataTable dt = await Task.Run(() => KhachHangBLL.TimKiem(keyword));
                        DvgKhachHang.DataSource = dt;
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
                };

                // Setup responsive toolbar with better layout
                InitializeResponsiveToolbar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message);
            }
        }

        private void InitializeResponsiveToolbar()
        {
            try
            {
                if (uiPanel1 == null) return;

                // Hook resize event for toolbar re-layout
                this.Resize += (s, e) => AdjustToolbarLayout();
                uiPanel1.Resize += (s, e) => AdjustToolbarLayout();

                // Initial layout
                AdjustToolbarLayout();
            }
            catch { }
        }

        private void AdjustToolbarLayout()
        {
            try
            {
                if (uiPanel1 == null || uiPanel1.Controls.Count == 0) return;

                // Calculate available space
                int panelWidth = uiPanel1.ClientSize.Width;
                int panelHeight = uiPanel1.ClientSize.Height;

                // Get search textbox and reserve space for it
                var txtTimKiemCtrl = uiPanel1.Controls["txtTimKiem"];
                int reserved = (txtTimKiemCtrl?.Width ?? 250) + 30;

                // Get all buttons and arrange them uniformly
                var buttons = uiPanel1.Controls.OfType<Button>()
                    .Where(b => b.Name != "btnLuu" && b.Name != "btnHuy")
                    .OrderBy(b => b.TabIndex)
                    .ToList();

                if (buttons.Count == 0) return;

                int availableWidth = panelWidth - reserved - 20;
                int btnWidth = Math.Max(60, availableWidth / buttons.Count - 6);
                int btnHeight = Math.Max(40, panelHeight - 20);
                int yPos = (panelHeight - btnHeight) / 2;

                int xPos = (txtTimKiemCtrl?.Width ?? 250) + 30;
                foreach (var btn in buttons)
                {
                    btn.Width = btnWidth;
                    btn.Height = btnHeight;
                    btn.Location = new Point(xPos, yPos);
                    xPos += btnWidth + 6;
                }
            }
            catch { }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (printPreviewDialog1 != null && printDocument1 != null)
                {
                    printPreviewDialog1.Document = printDocument1;
                    printPreviewDialog1.ShowDialog();
                }
            }
            catch { }
        }

        #region XỬ LÝ DỮ LIỆU
        public async Task LoadDataAsync()
        {
            try
            {
                DataTable dt = await Task.Run(() => KhachHangBLL.GetList());
                DvgKhachHang.DataSource = dt;
                if (DvgKhachHang.Columns.Count > 0)
                {
                    // Tự co giãn các cột khít toàn bộ màn hình phẳng
                    DvgKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetInput()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtDiUng.Clear();
            txtGhiChu.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void txtDoAccess(bool allow)
        {
            txtTenKH.Enabled = allow;
            txtSDT.Enabled = allow;
            txtDiaChi.Enabled = allow;
            txtDiUng.Enabled = allow;
            txtGhiChu.Enabled = allow;
            dtpNgaySinh.Enabled = allow;
        }
        #endregion

        #region ĐIỀU KHIỂN GIAO DIỆN (ĐÃ TỐI ƯU ẨN/HIỆN NÚT)
        private void SetState(string state)
        {
            try
            {
                actionState = state;

                switch (state)
                {
                    case "Default":
                        btnThem.Visible = true;
                        btnSua.Visible = true;
                        btnXoa.Visible = true;
                        btnIn.Visible = true;
                        btnXuatExcel.Visible = true;
                        btnLuu.Visible = false;
                        btnHuy.Visible = false;

                        txtMaKH.Enabled = false;
                        txtMaKH.BackColor = SystemColors.Control;
                        txtDoAccess(false);

                        DvgKhachHang.ReadOnly = true;
                        DvgKhachHang.Enabled = true;
                        ResetInput();
                        break;

                    case "Them":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = false;
                        btnIn.Visible = false;
                        btnXuatExcel.Visible = false;
                        btnLuu.Visible = true;
                        btnHuy.Visible = true;

                        ResetInput();

                        txtMaKH.Enabled = true;
                        txtMaKH.BackColor = Color.White;
                        txtDoAccess(true);

                        DvgKhachHang.ReadOnly = true;
                        DvgKhachHang.Enabled = false;
                        txtMaKH.Focus();
                        break;

                    case "SuaXoa":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = true;
                        btnIn.Visible = false;
                        btnXuatExcel.Visible = false;
                        btnLuu.Visible = true;
                        btnHuy.Visible = true;

                        txtMaKH.Enabled = false;
                        txtMaKH.BackColor = SystemColors.Control;
                        txtDoAccess(true);

                        DvgKhachHang.ReadOnly = true;
                        DvgKhachHang.Enabled = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi điều khiển nút: " + ex.Message);
            }
        }
        #endregion

        #region SỰ KIỆN NÚT BẤM (EVENT HANDLERS)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng click chọn một khách hàng từ danh sách dưới lưới trước khi bấm cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetState("SuaXoa");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetState("Default");
            DvgKhachHang.ClearSelection();
            _ = LoadDataAsync();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaKH.Text))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn mã khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtMaKH.Enabled == false)
                {
                    bool result = KhachHangBLL.Sua(txtMaKH.Text, txtTenKH.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text, txtDiUng.Text, txtGhiChu.Text);
                    if (result)
                    {
                        MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    bool result = KhachHangBLL.Them(txtMaKH.Text, txtTenKH.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text, txtDiUng.Text, txtGhiChu.Text);

                    if (result)
                    {
                        MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại! Vui lòng kiểm tra lại mã trùng lặp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaKH.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa khỏi danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Xóa khách hàng {txtTenKH.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (KhachHangBLL.Xoa(txtMaKH.Text))
                    {
                        MessageBox.Show("Đã xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi"); }
        }

        private void DvgKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (actionState == "Them" || actionState == "SuaXoa") return;

            try
            {
                DataGridViewRow row = DvgKhachHang.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
                txtTenKH.Text = row.Cells["TenKH"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtDiUng.Text = row.Cells["DiUng"].Value?.ToString() ?? "";
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";

                if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                actionState = "Default";
                txtDoAccess(false);
                txtMaKH.Enabled = false;
                txtMaKH.BackColor = SystemColors.Control;
            }
            catch { }
        }

        private async void txtTimKiem_TextChanged()
        {
            string keyword = txtTimKiem.Text.Trim();
            if (keyword == "🔍Tìm kiếm") return;

            try
            {
                DataTable dt = await Task.Run(() => KhachHangBLL.TimKiem(keyword));
                DvgKhachHang.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
        }

        private async void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (DvgKhachHang.DataSource is not DataTable dt || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new() { Filter = "Excel Workbook|*.xlsx", FileName = "DS_KhachHang.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using ExcelPackage pck = new();
                    var ws = pck.Workbook.Worksheets.Add("KhachHang");
                    ws.Cells["A1"].LoadFromDataTable(dt, true);
                    ws.Cells.AutoFitColumns();
                    pck.SaveAs(new FileInfo(sfd.FileName));
                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi Excel: " + ex.Message, "Lỗi hệ thống"); }
        }
        #endregion

        #region IN ẤN THÔNG TIN
        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            Font fontTieuDe = new Font("Arial", 18, FontStyle.Bold);
            Font fontSubTitle = new Font("Arial", 10, FontStyle.Italic);
            Font fontHeaderBang = new Font("Arial", 11, FontStyle.Bold);
            Font fontChuThuong = new Font("Arial", 10, FontStyle.Regular);

            Brush brushDen = Brushes.Black;
            Brush brushXanh = new SolidBrush(Color.FromArgb(30, 80, 160));
            Pen penNetVat = new Pen(Color.Gray, 1);
            Pen penDamXanh = new Pen(Color.FromArgb(30, 80, 160), 2);

            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            string tieuDe = "DANH SÁCH KHÁCH HÀNG";
            SizeF szTieuDe = e.Graphics.MeasureString(tieuDe, fontTieuDe);
            int xTieuDe = (e.PageBounds.Width - (int)szTieuDe.Width) / 2;
            e.Graphics.DrawString(tieuDe, fontTieuDe, brushXanh, xTieuDe, y);
            y += 30;

            string subTitle = "Hệ thống quản lý phòng khám";
            SizeF szSub = e.Graphics.MeasureString(subTitle, fontSubTitle);
            e.Graphics.DrawString(subTitle, fontSubTitle, Brushes.Gray,
                (e.PageBounds.Width - szSub.Width) / 2, y);
            y += 25;


            e.Graphics.DrawLine(penDamXanh, x, y, e.MarginBounds.Right, y);
            y += 8;

            e.Graphics.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                fontChuThuong, brushDen, x, y);
            y += 25;

            int[] doRongCot = { 80, 180, 110, 200 };
            string[] tieuDeCot = { "Mã KH", "Tên khách hàng", "Số điện thoại", "Địa chỉ" };
            int rowHeight = 25;

            int xHienTai = x;
            for (int i = 0; i < tieuDeCot.Length; i++)
            {
                // Nền header xanh
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(30, 80, 160)),
                    xHienTai, y, doRongCot[i], rowHeight);
                e.Graphics.DrawRectangle(penNetVat, xHienTai, y, doRongCot[i], rowHeight);
                e.Graphics.DrawString(tieuDeCot[i], fontHeaderBang, Brushes.White,
                    xHienTai + 5, y + 5);
                xHienTai += doRongCot[i];
            }
            y += rowHeight;

            // --- Dữ liệu ---
            bool toMau = false;
            foreach (DataGridViewRow row in DvgKhachHang.Rows)
            {
                if (row.IsNewRow) continue;

                string maKH = row.Cells["MaKH"].Value?.ToString() ?? "";
                string tenKH = row.Cells["TenKH"].Value?.ToString() ?? "";
                string sdt = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                string diaChi = row.Cells["DiaChi"].Value?.ToString() ?? "";

                string[] duLieuDong = { maKH, tenKH, sdt, diaChi };

                xHienTai = x;
                Brush brushNen = toMau
                    ? new SolidBrush(Color.FromArgb(235, 240, 255))
                    : Brushes.White;

                for (int i = 0; i < duLieuDong.Length; i++)
                {
                    e.Graphics.FillRectangle(brushNen, xHienTai, y, doRongCot[i], rowHeight);
                    e.Graphics.DrawRectangle(penNetVat, xHienTai, y, doRongCot[i], rowHeight);
                    e.Graphics.DrawString(duLieuDong[i], fontChuThuong, brushDen,
                        xHienTai + 5, y + 5);
                    xHienTai += doRongCot[i];
                }

                y += rowHeight;
                toMau = !toMau;

                if (y + 50 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true; 
                    break;
                }
            }


            e.Graphics.DrawLine(penDamXanh, x, y + 5, e.MarginBounds.Right, y + 5);
            e.Graphics.DrawString($"Tổng số khách hàng: {DvgKhachHang.Rows.Count - 1}",
                fontChuThuong, brushDen, x, y + 10);

        }
        #endregion

        private void btnIn_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (printPreviewDialog1 != null && printDocument1 != null)
                {
                    printPreviewDialog1.Document = printDocument1;
                    printPreviewDialog1.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in ấn: " + ex.Message, "Lỗi hệ thống");
            }
        }
    }
}