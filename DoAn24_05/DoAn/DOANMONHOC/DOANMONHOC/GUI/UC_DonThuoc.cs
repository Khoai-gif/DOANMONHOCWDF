#nullable disable

using DOANMONHOC.BLL;
using DOANMONHOC.Models;
using OfficeOpenXml;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_DonThuoc : UserControl
    {
        private readonly DonThuocBLL donThuocBll = new();
        private readonly UC_NhanDien ucNhanDien = new();
        private readonly UCChatBox ucChat = new();
        private readonly UC_DanhSachDonThuoc ucDanhSach = new();

        // Biến cờ phân biệt hành động hiện tại: "Default", "Them", hoặc "SuaXoa"
        private string actionState = "Default";

        public UC_DonThuoc()
        {
            InitializeComponent();

            ucDanhSach.DgvDonThuocSelected += (maThuoc) =>
            {
                // CHẶN BẤM CHỌN DÒNG KHI ĐANG THÊM MỚI HOẶC ĐANG SỬA: 
                if (actionState == "Them" || actionState == "SuaXoa") return;

                if (ucDanhSach.DvgDonThuoc.CurrentRow != null)
                {
                    var row = ucDanhSach.DvgDonThuoc.CurrentRow;

                    txtMaThuoc.Text = row.Cells["MaThuoc"].Value?.ToString()?.Trim();
                    txtTenThuoc.Text = row.Cells["TenThuoc"].Value?.ToString()?.Trim();
                    txtThanhPhan.Text = row.Cells["ThanhPhan"].Value?.ToString()?.Trim();
                    txtHamLuong.Text = row.Cells["HamLuong"].Value?.ToString()?.Trim();
                    txtTheTich.Text = row.Cells["TheTich"].Value?.ToString()?.Trim();
                    txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString();
                    cboDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
                    cboMaLoai.Text = row.Cells["MaLoai"].Value?.ToString();
                    txtCachDung.Text = row.Cells["CachDung"].Value?.ToString()?.Trim();
                    txtDoiTuong.Text = row.Cells["DoiTuongSuDung"].Value?.ToString()?.Trim();
                    txtMaVach.Text = row.Cells["MaVach"].Value?.ToString()?.Trim();

                    // CHỈNH SỬA QUAN TRỌNG: Đổ dữ liệu lên xem nhưng giữ nguyên form nhập bị khóa (Default)
                    // Muốn chỉnh sửa thông tin, người dùng bắt buộc phải bấm nút Cập nhật (btnSua)
                    actionState = "Default";
                    txtDoAccess(false);
                    txtMaThuoc.Enabled = false;
                    txtMaThuoc.BackColor = SystemColors.Control;
                }
            };

            this.Load += async (s, e) =>
            {
                await LoadDataAsync();
                SetState("Default");
                PhanQuyenONhapGia();
            };

            // Sự kiện AI Nhận diện
            ucNhanDien.OnRecognitionFinished += (dt) =>
            {
                if (this.InvokeRequired) this.Invoke(new Action(() => UpdateUIAfterRecognition(dt)));
                else UpdateUIAfterRecognition(dt);
            };

            ucNhanDien.OnRequestChatAI += (base64) =>
            {
                if (this.InvokeRequired) this.Invoke(new Action(() => ShowChatWithAI(base64)));
                else ShowChatWithAI(base64);
            };
        }

        #region ĐIỀU KHIỂN GIAO DIỆN
        private void SetState(string state)
        {
            try
            {
                actionState = state; // Ghi nhận trạng thái hành động hiện tại

                switch (state)
                {
                    case "Default":
                        // BAN ĐẦU: Hiện các nút chức năng chính, ẩn nút Lưu và Hủy
                        BtnThem.Visible = true;
                        BtnSua.Visible = true;
                        BtnXoa.Visible = true;
                        BtnLuu.Visible = false;
                        BtnHuyBo.Visible = false;

                        txtMaThuoc.Enabled = false;
                        txtMaThuoc.BackColor = SystemColors.Control; // Đổi màu xám biểu thị đang khóa
                        txtDoAccess(false); // Khóa hoàn toàn ô nhập thông tin chi tiết

                        if (ucDanhSach.DvgDonThuoc != null)
                        {
                            ucDanhSach.DvgDonThuoc.ReadOnly = true;
                            ucDanhSach.DvgDonThuoc.Enabled = true; // Mở lưới con cho chọn dòng xem
                        }

                        ResetInput();
                        break;

                    case "Them":
                        // KHI ẤN THÊM: Hiện nút Lưu và Hủy để nhập mới, ẩn các nút chức năng khác
                        BtnThem.Visible = false;
                        BtnSua.Visible = false;
                        BtnXoa.Visible = false;
                        BtnLuu.Visible = true;
                        BtnHuyBo.Visible = true;

                        ResetInput();

                        txtMaThuoc.Enabled = true;
                        txtMaThuoc.BackColor = Color.White; // Đổi màu trắng biểu thị được nhập
                        txtDoAccess(true); // Mở khóa nhập thông tin chi tiết

                        if (ucDanhSach.DvgDonThuoc != null)
                        {
                            ucDanhSach.DvgDonThuoc.ReadOnly = true;
                            ucDanhSach.DvgDonThuoc.Enabled = false; // Khóa lưới tạm thời khi nhập mới
                        }
                        txtMaThuoc.Focus();
                        break;

                    case "SuaXoa":
                        // KHI ẤN CẬP NHẬT: Hiện nút Lưu và Hủy để sửa đổi, ẩn các nút chức năng khác
                        BtnThem.Visible = false;
                        BtnSua.Visible = false;
                        BtnXoa.Visible = true;
                        BtnLuu.Visible = true;
                        BtnHuyBo.Visible = true;

                        txtMaThuoc.Enabled = false;
                        txtMaThuoc.BackColor = SystemColors.Control;
                        txtDoAccess(true);

                        if (ucDanhSach.DvgDonThuoc != null)
                        {
                            ucDanhSach.DvgDonThuoc.ReadOnly = true;
                            ucDanhSach.DvgDonThuoc.Enabled = false;
                        }
                        break;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi giao diện: " + ex.Message); }
        }

        private void ResetInput()
        {
            txtMaThuoc.Clear(); txtTenThuoc.Clear(); txtThanhPhan.Clear();
            txtHamLuong.Clear(); txtTheTich.Clear(); txtGiaBan.Text = "0";
            txtCachDung.Clear(); txtDoiTuong.Clear(); txtMaVach.Clear();
            if (cboDonViTinh.Items.Count > 0) cboDonViTinh.SelectedIndex = 0;
            if (cboMaLoai.Items.Count > 0) cboMaLoai.SelectedIndex = 0;
        }

        // Hàm hỗ trợ bật/tắt nhanh trạng thái cho phép nhập liệu của các TextBox thông tin
        private void txtDoAccess(bool allow)
        {
            txtTenThuoc.Enabled = allow;
            txtThanhPhan.Enabled = allow;
            txtHamLuong.Enabled = allow;
            txtTheTich.Enabled = allow;
            txtGiaBan.Enabled = allow;
            txtCachDung.Enabled = allow;
            txtDoiTuong.Enabled = allow;
            txtMaVach.Enabled = allow;
            cboDonViTinh.Enabled = allow;
            cboMaLoai.Enabled = allow;
        }

        private void ShowUserControl(UserControl uc)
        {
            if (GrpTTT == null) return;
            GrpTTT.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            GrpTTT.Controls.Add(uc);
            uc.BringToFront();
            uc.Show();
        }

        private void UpdateUIAfterRecognition(DataTable dt)
        {
            ShowUserControl(ucDanhSach);
            ucDanhSach.HienThiDuLieuNhanDien(dt);
        }

        private void ShowChatWithAI(string base64)
        {
            ShowUserControl(ucChat);
            ucChat.NhanAnhVaTuVan(base64);
        }
        #endregion

        #region SỰ KIỆN NÚT BẤM CHỨC NĂNG



        private void btnCapNhat_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtMaThuoc.Text))
            {
                MessageBox.Show("Vui lòng click chọn một loại thuốc từ danh sách trước khi bấm cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetState("SuaXoa");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SetState("Them");
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            SetState("Default");
            if (ucDanhSach.DvgDonThuoc != null) ucDanhSach.DvgDonThuoc.ClearSelection();
            _ = LoadDataAsync();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            btnCapNhat_Click(sender, e);
        }
        private void btnNhanDien_Click_1(object sender, EventArgs e) => ShowUserControl(ucNhanDien);


        // Nút Lưu gộp chung xử lý hành động Thêm hoặc Sửa dựa trên trạng thái điều khiển ô Khóa chính
        private async void btnLuu_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaThuoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn mã thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal gia = decimal.TryParse(txtGiaBan.Text, out decimal g) ? g : 0;


                if (txtMaThuoc.Enabled == false)
                {
                    bool res = donThuocBll.Sua(
                      txtMaThuoc.Text.Trim(), txtTenThuoc.Text, txtThanhPhan.Text,
                      txtHamLuong.Text, cboDonViTinh.Text, txtTheTich.Text,
                      gia, cboMaLoai.Text, txtCachDung.Text,
                      txtDoiTuong.Text, txtMaVach.Text);

                    if (res)
                    {
                        MessageBox.Show("Cập nhật thông tin thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                    bool res = donThuocBll.Them(
                      txtMaThuoc.Text.Trim(), txtTenThuoc.Text, txtThanhPhan.Text,
                      txtHamLuong.Text, cboDonViTinh.Text, txtTheTich.Text,
                      gia, cboMaLoai.Text, txtCachDung.Text,
                      txtDoiTuong.Text, txtMaVach.Text);

                    if (res)
                    {
                        MessageBox.Show("Thêm thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string maXoa = txtMaThuoc.Text.Trim();
                if (string.IsNullOrEmpty(maXoa))
                {
                    MessageBox.Show("Vui lòng chọn thuốc cần xóa khỏi danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Xác nhận xóa mã thuốc: {maXoa}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (donThuocBll.Xoa(maXoa))
                    {
                        MessageBox.Show("Xóa thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại! Kiểm tra lại.");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        #endregion

        #region LOAD VÀ TÌM KIẾM DỮ LIỆU
        public async Task LoadDataAsync()
        {
            try
            {
                DataTable? dt = await Task.Run(() => donThuocBll.GetList());
                ShowUserControl(ucDanhSach);
                ucDanhSach.HienThiDuLieuNhanDien(dt);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void txtTimKiem_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                DataTable? dt;
                if (string.IsNullOrEmpty(keyword) || keyword == "🔍Tìm kiếm")
                    dt = await Task.Run(() => donThuocBll.GetList());
                else
                    dt = await Task.Run(() => donThuocBll.TimKiem(keyword));

                ShowUserControl(ucDanhSach);
                ucDanhSach.HienThiDuLieuNhanDien(dt);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); }
        }
        #endregion

        #region XUẤT EXCEL VÀ IN ẤN
        private void btnXuatExcel_Click_1(object sender, EventArgs e)
        {
            try
            {
                DataGridView dgv = ucDanhSach.DvgDonThuoc;

                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel Files (*.xlsx)|*.xlsx";
                sfd.FileName = "BaoCaoThuoc_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage pck = new ExcelPackage(new FileInfo(sfd.FileName)))
                    {
                        ExcelWorksheet ws = pck.Workbook.Worksheets.Add("DonThuoc");

                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            ws.Cells[1, i + 1].Value = dgv.Columns[i].HeaderText;
                            ws.Cells[1, i + 1].Style.Font.Bold = true;
                            ws.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
                        }

                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgv.Columns.Count; j++)
                            {
                                ws.Cells[i + 2, j + 1].Value = dgv.Rows[i].Cells[j].Value?.ToString();
                            }
                        }

                        ws.Cells[ws.Dimension.Address].AutoFitColumns();
                        pck.Save();
                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }



        #endregion

        private void btnIn_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThuoc.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn một loại thuốc từ danh sách để in đơn!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            printPreviewDialog1.Document = printDocument1;
            if (printPreviewDialog1 is Form f)
                f.WindowState = FormWindowState.Maximized;

            printPreviewDialog1.ShowDialog();
        }


        private void PhanQuyenONhapGia()
        {
            // Kiểm tra an toàn dữ liệu quyền trong Session
            if (string.IsNullOrWhiteSpace(UserSession.Quyen)) return;

            string quyenHienTai = UserSession.Quyen.Trim().ToLower();

            // Nếu là nhân viên (user) thì khóa không cho chỉnh sửa ô giá tiền
            if (quyenHienTai == "user")
            {
                // Khóa không cho gõ sửa trực tiếp trên TextBox giá tiền
                // Thay "txtGiaTien" bằng đúng tên TextBox giá tiền của bạn
                txtGiaBan.ReadOnly = true;

                // (Tùy chọn) Đổi màu nền sang màu xám nhẹ để nhân viên biết là không sửa được
                txtGiaBan.BackColor = Color.LightGray;
            }
            else
            {
                // Nếu là Admin thì cho phép sửa bình thường
                txtGiaBan.ReadOnly = false;
                txtGiaBan.BackColor = Color.White;
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int pageWidth = 850;


            Font fTieuDe = new Font("Arial", 22, FontStyle.Bold);
            Font fSubTitle = new Font("Arial", 11, FontStyle.Italic);
            Font fLabel = new Font("Arial", 12, FontStyle.Bold);
            Font fValue = new Font("Arial", 12, FontStyle.Regular);
            Font fChuKy = new Font("Arial", 11, FontStyle.Italic);


            string tieuDe = "ĐƠN THUỐC";
            SizeF szTieuDe = g.MeasureString(tieuDe, fTieuDe);
            g.DrawString(tieuDe, fTieuDe, Brushes.DarkBlue, (pageWidth - szTieuDe.Width) / 2, 40);

            string subTitle = "Phòng khám - Hệ thống quản lý thuốc";
            SizeF szSub = g.MeasureString(subTitle, fSubTitle);
            g.DrawString(subTitle, fSubTitle, Brushes.Gray, (pageWidth - szSub.Width) / 2, 75);


            g.DrawLine(new Pen(Color.DarkBlue, 2), 80, 105, pageWidth - 80, 105);


            g.DrawString("Ngày kê đơn: " + DateTime.Now.ToString("dd/MM/yyyy"), fValue, Brushes.Black, 80, 115);


            int y = 160;
            int labelX = 80;
            int valueX = 220;
            int lineH = 35;

            void DrawRow(string label, string value, int posY)
            {
                g.DrawString(label, fLabel, Brushes.Black, labelX, posY);
                g.DrawString(value, fValue, Brushes.Black, valueX, posY);
                g.DrawLine(new Pen(Color.LightGray, 1), labelX, posY + 28, pageWidth - 80, posY + 28);
            }

            DrawRow("Mã thuốc:", txtMaThuoc.Text, y);
            DrawRow("Tên thuốc:", txtTenThuoc.Text, y + lineH);
            DrawRow("Hàm lượng:", txtHamLuong.Text, y + lineH * 2);
            DrawRow("Cách dùng:", txtCachDung.Text, y + lineH * 3);
            DrawRow("Đối tượng:", txtDoiTuong.Text, y + lineH * 4);


            g.DrawLine(new Pen(Color.DarkBlue, 2), 80, y + lineH * 5 + 10, pageWidth - 80, y + lineH * 5 + 10);


            int kyY = y + lineH * 5 + 30;
            g.DrawString("Bác sĩ chỉ định", fLabel, Brushes.Black, 580, kyY);
            g.DrawString("(Ký và ghi rõ họ tên)", fChuKy, Brushes.Gray, 565, kyY + 25);
            g.DrawString("................................", fChuKy, Brushes.Black, 570, kyY + 80);
        }
    }
}