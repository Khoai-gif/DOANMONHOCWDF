#nullable disable

using DOANMONHOC.BLL;
using OfficeOpenXml;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;

namespace DOANMONHOC.GUI
{
    public partial class UC_NhanVien : UserControl
    {
        // Biến cờ phân biệt hành động hiện tại: "Default", "Them", hoặc "SuaXoa"
        private string actionState = "Default";

        public UC_NhanVien()
        {
            InitializeComponent();
            DvgNhanVien.Dock = DockStyle.Fill;
            // Tự động giãn đều tất cả các cột cho vừa khít chiều rộng của DataGridView
            DvgNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            try
            {
                this.Load += async (s, e) =>
                {
                    SetState("Default");
                    await LoadDataAsync();
                    if (cboLocChucVu.Items.Count > 0)
                        cboLocChucVu.SelectedIndex = 0;
                };

                // Đăng ký sự kiện tự động căn chỉnh lại các nút khi panel thay đổi kích thước
                if (uiPanel1 != null)
                {
                    uiPanel1.SizeChanged += (s, e) => AdjustToolbarLayout();
                }

                // Đăng ký các sự kiện điều khiển Trạng thái (State) giao diện
                btnThem.Click += (s, e) => SetState("Them");
                btnSua.Click += (s, e) => BtnSua_Click(s, e);
                btnHuy.Click += async (s, e) => await BtnHuy_Click(s, e);
                btnLuu.Click += async (s, e) => await BtnLuu_Click(s, e);
                btnXoa.Click += async (s, e) => await BtnXoa_Click(s, e);

                // Đăng ký sự kiện nút Xuất Excel và In ấn
                button9.Click += BtnXuatExcel_Click;
                if (btnIn != null) btnIn.Click += BtnIn_Click; // ĐÃ SỬA: Gán sự kiện cho nút In

                DvgNhanVien.CellClick += DvgNhanVien_CellClick;
                txtTimKiem.TextChanged += async (s, e) => await TimKiemAsync();
                cboLocChucVu.SelectedIndexChanged += async (s, e) => await LocChucVuAsync();

                // Đăng ký sự kiện in ấn
                if (printDocument1 != null)
                {
                    printDocument1.PrintPage += PrintDocument1_PrintPage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdjustToolbarLayout()
        {
            try
            {
                if (uiPanel1 == null || uiPanel1.Controls.Count == 0) return;

                int panelWidth = uiPanel1.ClientSize.Width;
                int panelHeight = uiPanel1.ClientSize.Height;

                // 1. Định vị ô Tìm kiếm bên trái
                var txtTimKiemCtrl = uiPanel1.Controls["txtTimKiem"];
                if (txtTimKiemCtrl != null)
                {
                    txtTimKiemCtrl.Location = new Point(15, (panelHeight - txtTimKiemCtrl.Height) / 2);
                }

                // 2. Định vị ComboBox lọc chức vụ kế bên ô Tìm kiếm
                var comboBoxes = uiPanel1.Controls.OfType<ComboBox>().ToList();
                Control cboLocCtrl = null;
                if (comboBoxes.Count > 0 && txtTimKiemCtrl != null)
                {
                    cboLocCtrl = comboBoxes[0];
                    cboLocCtrl.Location = new Point(txtTimKiemCtrl.Right + 10, (panelHeight - cboLocCtrl.Height) / 2);
                }

                // 3. Lấy danh sách các nút thao tác chính (bỏ qua Lưu và Hủy vì 2 nút này nằm ở vùng nhập liệu)
                var buttons = uiPanel1.Controls.OfType<Button>()
                    .Where(b => b.Name != "btnLuu" && b.Name != "btnHuy")
                    .OrderBy(b => b.TabIndex)
                    .ToList();

                if (buttons.Count == 0) return;

                // --- CẤU HÌNH KÍCH THƯỚC NÚT TO LÊN VÀ RẢI ĐỀU ---
                int btnWidth = 200;   // Chiều rộng nút 200px
                int btnHeight = 50;   // Chiều cao nút 50px
                int yPos = (panelHeight - btnHeight) / 2;

                // Xác định tọa độ bắt đầu của vùng chứa nút
                int startX = 20;
                if (cboLocCtrl != null) startX = cboLocCtrl.Right + 30;
                else if (txtTimKiemCtrl != null) startX = txtTimKiemCtrl.Right + 30;

                // Tọa độ kết thúc (cách mép phải panel 15px)
                int endX = panelWidth - 15;
                int availableSpace = endX - startX;
                int totalButtonsWidth = buttons.Count * btnWidth;

                int spacing;
                // Nếu không đủ chỗ thì ép các nút sát nhau, nếu thừa chỗ thì rải đều khoảng cách (Spacing)
                if (availableSpace > totalButtonsWidth && buttons.Count > 1)
                {
                    spacing = (availableSpace - totalButtonsWidth) / (buttons.Count - 1);
                }
                else
                {
                    spacing = 10; // Khoảng cách mặc định tối thiểu
                }

                // Tiến hành đặt vị trí cho các nút từ trái qua phải một cách đều đặn
                int currentX = startX;
                for (int i = 0; i < buttons.Count; i++)
                {
                    var btn = buttons[i];
                    btn.Width = btnWidth;
                    btn.Height = btnHeight;
                    btn.Location = new Point(currentX, yPos);

                    // Tăng tọa độ X cho nút tiếp theo
                    currentX += (btnWidth + spacing);
                }
            }
            catch { }
        }

        private void BtnIn_Click(object sender, EventArgs e)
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
                MessageBox.Show("Lỗi xem trước bản in: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region XỬ LÝ DỮ LIỆU
        private async Task LoadDataAsync()
        {
            try
            {
                var data = await Task.Run(() => NhanVienBLL.GetList());
                DvgNhanVien.DataSource = data;

                // Kiểm tra null an toàn cho Columns
                var cols = DvgNhanVien.Columns;
                if (cols.Contains("MatKhau")) cols["MatKhau"].Visible = false;
                if (cols.Contains("Email")) cols["Email"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task TimKiemAsync()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (keyword == "🔍Tìm kiếm" || string.IsNullOrEmpty(keyword))
                {
                    await LoadDataAsync();
                    return;
                }
                DvgNhanVien.DataSource = await Task.Run(() => NhanVienBLL.TimKiem(keyword));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LocChucVuAsync()
        {
            try
            {
                string chucVuDuocChon = cboLocChucVu.Text;
                if (string.IsNullOrEmpty(chucVuDuocChon)) return;

                DataTable dt = await Task.Run(() => NhanVienBLL.LocChucVu(chucVuDuocChon));
                DvgNhanVien.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc chức vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetInput()
        {
            txtMaNV.Clear(); txtTenNV.Clear(); txtTenDangNhap.Clear(); txtMatKhau.Clear();
            txtSDT.Clear(); txtDiaChi.Clear(); txtChucVu.Clear(); txtEmail.Clear();
            txtLuong.Text = "0";
            dtpNgaySinh.Value = dtpNgayVaoLam.Value = DateTime.Now;

            if (cboTinhTrang == null || cboTinhTrang.Items.Count <= 0)
                return;
            cboTinhTrang.SelectedIndex = 0;
        }

        private void TxtDoAccess(bool allow)
        {
            if (groupBox3 != null) groupBox3.Enabled = allow;
            txtTenNV.Enabled = allow;
            txtTenDangNhap.Enabled = allow;
            txtMatKhau.Enabled = allow;
            txtChucVu.Enabled = allow;
            txtSDT.Enabled = allow;
            txtEmail.Enabled = allow;
            txtLuong.Enabled = allow;
            txtDiaChi.Enabled = allow;
            cboTinhTrang.Enabled = allow;
            dtpNgaySinh.Enabled = allow;
            dtpNgayVaoLam.Enabled = allow;
        }
        #endregion

        #region ĐIỀU KHIỂN GIAO DIỆN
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
                        if (btnLuu != null) btnLuu.Visible = false;
                        if (btnHuy != null) btnHuy.Visible = false;

                        txtMaNV.Enabled = false;
                        txtMaNV.BackColor = SystemColors.Control;
                        TxtDoAccess(false);

                        DvgNhanVien.ReadOnly = true;
                        DvgNhanVien.Enabled = true;
                        ResetInput();
                        break;

                    case "Them":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = false;
                        if (btnLuu != null) btnLuu.Visible = true;
                        if (btnHuy != null) btnHuy.Visible = true;

                        ResetInput();

                        txtMaNV.Enabled = true;
                        txtMaNV.BackColor = Color.White;
                        TxtDoAccess(true);

                        DvgNhanVien.ReadOnly = true;
                        DvgNhanVien.Enabled = false;
                        txtMaNV.Focus();
                        break;

                    case "SuaXoa":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = true;
                        if (btnLuu != null) btnLuu.Visible = true;
                        if (btnHuy != null) btnHuy.Visible = true;

                        txtMaNV.Enabled = false;
                        txtMaNV.BackColor = SystemColors.Control;
                        TxtDoAccess(true);

                        DvgNhanVien.ReadOnly = true;
                        DvgNhanVien.Enabled = false;
                        break;
                }
                AdjustToolbarLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi điều khiển nút: " + ex.Message);
            }
        }
        #endregion

        #region SỰ KIỆN CHỨC NĂNG
        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng click chọn một nhân viên từ danh sách dưới lưới trước khi bấm cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetState("SuaXoa");
        }

        private async Task BtnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                SetState("Default");
                DvgNhanVien.ClearSelection();
                await LoadDataAsync();
            }
            catch { }
        }

        private async Task BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtLuong.Text, out decimal luong))
                {
                    luong = 0;
                }

                if (actionState == "SuaXoa")
                {
                    bool result = await Task.Run(() => NhanVienBLL.Sua(
                        txtMaNV.Text, txtTenNV.Text, txtTenDangNhap.Text, txtMatKhau.Text,
                        txtChucVu.Text, txtSDT.Text, dtpNgaySinh.Value, dtpNgayVaoLam.Value,
                        cboTinhTrang.Text, luong, txtDiaChi.Text, txtEmail.Text));

                    if (result)
                    {
                        MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (actionState == "Them")
                {
                    bool result = await Task.Run(() => NhanVienBLL.Them(
                        txtMaNV.Text, txtTenNV.Text, txtTenDangNhap.Text, txtMatKhau.Text,
                        txtChucVu.Text, txtSDT.Text, dtpNgaySinh.Value, dtpNgayVaoLam.Value,
                        cboTinhTrang.Text, luong, txtDiaChi.Text, txtEmail.Text));

                    if (result)
                    {
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private async Task BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa khỏi danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Xóa nhân viên {txtTenNV.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool result = await Task.Run(() => NhanVienBLL.Xoa(txtMaNV.Text));
                    if (result)
                    {
                        MessageBox.Show("Đã xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi"); }
        }

        private void DvgNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Chặn chọn dòng khác khi đang trong tiến trình Thêm hoặc sửa đổi dở dang
            if (actionState is "Them" or "SuaXoa") return;

            try
            {
                DataGridViewRow row = DvgNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
                txtTenNV.Text = row.Cells["TenNV"].Value?.ToString() ?? "";
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                txtChucVu.Text = row.Cells["ChucVu"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                if (row.Cells["NgayVaoLam"].Value != DBNull.Value && row.Cells["NgayVaoLam"].Value != null)
                    dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);

                cboTinhTrang.Text = row.Cells["TinhTrang"].Value?.ToString() ?? "";
                txtLuong.Text = row.Cells["Luong"].Value?.ToString() ?? "0";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

                actionState = "Default";
                TxtDoAccess(false);
                txtMaNV.Enabled = false;
                txtMaNV.BackColor = SystemColors.Control;
            }
            catch { }
        }

        private void BtnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (DvgNhanVien.DataSource is not DataTable dt || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new() { Filter = "Excel Workbook|*.xlsx", FileName = "DS_NhanVien.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // ĐẶT CONTEXT BẢN QUYỀN EPPLUS ĐỂ TRÁNH LỖI LICENSE CRASH PHẦN MỀM
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    using ExcelPackage pck = new();
                    var ws = pck.Workbook.Worksheets.Add("NhanVien");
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
        private void PrintDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fontTieuDe = new("Arial", 20, FontStyle.Bold);
            Font fontHeaderBang = new("Arial", 10, FontStyle.Bold);
            Font fontChuThuong = new("Arial", 10, FontStyle.Regular);
            Font fontNgayIn = new("Arial", 9, FontStyle.Italic);

            // Màu sắc
            Color mauXanhDam = Color.FromArgb(31, 73, 125);      
            Color mauXanhNhat = Color.FromArgb(189, 215, 238);   
            Color mauDongChan = Color.FromArgb(242, 242, 242);   
            Color mauVienBang = Color.FromArgb(31, 73, 125);     

            Brush brushTrang = Brushes.White;
            Brush brushDen = Brushes.Black;
            Brush brushHeaderBang = new SolidBrush(mauXanhNhat);
            Brush brushDongChan = new SolidBrush(mauDongChan);
            Brush brushTieuDe = new SolidBrush(mauXanhDam);
            Pen penVienBang = new(mauVienBang, 1);

            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            // ── THANH TIÊU ĐỀ NỀN XANH ──
            string tieuDe = "DANH SÁCH NHÂN VIÊN";
            SizeF kichThuocTieuDe = e.Graphics.MeasureString(tieuDe, fontTieuDe);
            int xTieuDe = (e.PageBounds.Width - (int)kichThuocTieuDe.Width) / 2;

            // Vẽ nền tiêu đề
            Rectangle rectTieuDe = new(e.MarginBounds.Left, y - 5, e.MarginBounds.Width, 40);
            e.Graphics.FillRectangle(brushTieuDe, rectTieuDe);
            e.Graphics.DrawString(tieuDe, fontTieuDe, brushTrang, xTieuDe, y);
            y += 50;

            // ── ĐƯỜNG KẺ TRANG TRÍ ──
            e.Graphics.DrawLine(new Pen(mauXanhDam, 2), x, y, e.MarginBounds.Right, y);
            y += 8;

            // ── NGÀY IN ──
            string ngayIn = "Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            e.Graphics.DrawString(ngayIn, fontNgayIn, new SolidBrush(Color.Gray), x, y);
            y += 25;

            e.Graphics.DrawLine(new Pen(Color.LightGray, 1), x, y, e.MarginBounds.Right, y);
            y += 10;

            // ── HEADER BẢNG ──
            int[] doRongCot = { 80, 160, 130, 130, 150 };
            string[] tieuDeCot = { "Mã NV", "Họ và Tên", "Chức Vụ", "Số ĐT", "Tình Trạng" };

            int xHienTai = x;
            for (int i = 0; i < tieuDeCot.Length; i++)
            {
                // Nền xanh nhạt header
                e.Graphics.FillRectangle(brushHeaderBang, xHienTai, y, doRongCot[i], 28);
                e.Graphics.DrawRectangle(penVienBang, xHienTai, y, doRongCot[i], 28);

                // Căn giữa text header
                StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(tieuDeCot[i], fontHeaderBang, brushTieuDe,
                    new RectangleF(xHienTai, y, doRongCot[i], 28), sf);

                xHienTai += doRongCot[i];
            }
            y += 28;

            // ── DỮ LIỆU BẢNG ──
            int soDong = 0;
            foreach (DataGridViewRow row in DvgNhanVien.Rows)
            {
                if (row.IsNewRow) continue;

                xHienTai = x;

                string maNV = row.Cells["MaNV"].Value?.ToString() ?? "";
                string tenNV = row.Cells["TenNV"].Value?.ToString() ?? "";
                string chucVu = row.Cells["ChucVu"].Value?.ToString() ?? "";
                string sdt = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                string tinhTrang = row.Cells["TinhTrang"].Value?.ToString() ?? "";

                string[] duLieuDong = { maNV, tenNV, chucVu, sdt, tinhTrang };

                // Zebra striping: dòng chẵn có nền xám nhạt
                Brush brushNenDong = (soDong % 2 == 0) ? Brushes.White : brushDongChan;

                for (int i = 0; i < duLieuDong.Length; i++)
                {
                    e.Graphics.FillRectangle(brushNenDong, xHienTai, y, doRongCot[i], 24);
                    e.Graphics.DrawRectangle(new Pen(Color.LightSteelBlue, 1), xHienTai, y, doRongCot[i], 24);
                    e.Graphics.DrawString(duLieuDong[i], fontChuThuong, brushDen, xHienTai + 5, y + 5);
                    xHienTai += doRongCot[i];
                }

                y += 24;
                soDong++;

                if (y + 50 > e.MarginBounds.Bottom)
                {
                    y += 5;
                    e.Graphics.DrawLine(new Pen(mauXanhDam, 2), x, y, e.MarginBounds.Right, y);
                    y += 5;
                    e.Graphics.DrawString("--- Còn trang tiếp theo ---", fontNgayIn,
                        new SolidBrush(Color.Gray),
                        (e.PageBounds.Width - 150) / 2, y);
                    e.HasMorePages = true;
                    return;
                }
            }

            // ── ĐƯỜNG KẺ CUỐI BẢNG ──
            e.Graphics.DrawLine(new Pen(mauXanhDam, 2), x, y + 5, e.MarginBounds.Right, y + 5);

            e.HasMorePages = false;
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
                MessageBox.Show("Lỗi xem trước bản in: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}