#nullable disable

using DOANMONHOC.BLL;
using OfficeOpenXml; 
using System;
using System.Data;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_BaoCao : UserControl
    {
        // Biến cờ phân biệt hành động hiện tại: "Default", "Them", hoặc "SuaXoa"
        private string actionState = "Default";

        public UC_BaoCao()
        {
            InitializeComponent();
            dgvBaoCao.Dock = DockStyle.Fill;
            // Tự động giãn đều tất cả các cột cho vừa khít chiều rộng của DataGridView
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                this.Load += async (s, e) =>
                {
                    await LoadData();
                    SetState("Default");
                };

                // Đăng ký sự kiện trực tiếp trong Code để đảm bảo 100% không bị mất liên kết giao diện
                btnThem.Click -= btnThem_Click;
                btnThem.Click += btnThem_Click;

                btnCapNhat.Click -= btnCapNhat_Click;
                btnCapNhat.Click += btnCapNhat_Click;

                btnHuyBo.Click -= btnHuyBo_Click;
                btnHuyBo.Click += btnHuyBo_Click;

                btnLuu.Click -= btnLuu_Click;
                btnLuu.Click += btnLuu_Click;

                btnXoa.Click -= btnXoa_Click;
                btnXoa.Click += btnXoa_Click;

                btnXuatExcel.Click -= btnXuatExcel_Click;
                btnXuatExcel.Click += btnXuatExcel_Click;

                dgvBaoCao.CellClick -= dgvBaoCao_CellClick;
                dgvBaoCao.CellClick += dgvBaoCao_CellClick;

                txtTimKiem.TextChanged += async (s, e) => await txtTimKiem_TextChanged();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khởi tạo: " + ex.Message); }
        }

        #region XỬ LÝ DỮ LIỆU
        private async Task LoadData()
        {
            try
            {
                dgvBaoCao.DataSource = await Task.Run(() => BaoCaoBLL.GetList());
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private async Task txtTimKiem_TextChanged()
        {
            string key = txtTimKiem.Text.Trim();
            if (key == "🔍 Tìm kiếm" || string.IsNullOrEmpty(key))
            {
                await LoadData();
                return;
            }
            dgvBaoCao.DataSource = await Task.Run(() => BaoCaoBLL.TimKiem(key));
        }

        private void ResetInput()
        {
            txtMaBC.Clear(); txtTenBC.Clear(); txtNguoiTao.Clear(); txtNoiDung.Clear();
            txtDoanhThu.Text = "0"; txtSLThuoc.Text = "0"; txtSLKhach.Text = "0";
            if (cboLoaiBC.Items.Count > 0) cboLoaiBC.SelectedIndex = 0;
            dtpNgayBaoCao.Value = DateTime.Now;
        }

        // Hàm bật/tắt quyền chỉnh sửa của các TextBox thông tin chi tiết
        private void txtDoAccess(bool allow)
        {
            txtTenBC.Enabled = allow;
            cboLoaiBC.Enabled = allow;
            txtNguoiTao.Enabled = allow;
            txtNoiDung.Enabled = allow;
            txtDoanhThu.Enabled = allow;
            txtSLThuoc.Enabled = allow;
            txtSLKhach.Enabled = allow;
            dtpNgayBaoCao.Enabled = allow;
        }
        #endregion

        #region ĐIỀU KHIỂN GIAO DIỆN
        private void SetState(string state)
        {
            try
            {
                actionState = state; // Ghi nhận trạng thái hành động hiện tại

                switch (state)
                {
                    case "Default":
                        btnThem.Visible = true;
                        btnCapNhat.Visible = true;
                        btnXoa.Visible = true;
                        btnLuu.Visible = false;
                        btnHuyBo.Visible = false;

                        txtMaBC.Enabled = false;
                        txtMaBC.BackColor = SystemColors.Control; // Đổi màu xám biểu thị đang khóa
                        txtDoAccess(false);

                        dgvBaoCao.ReadOnly = true;
                        dgvBaoCao.Enabled = true;
                        ResetInput();
                        break;

                    case "Them":
                        btnThem.Visible = false;
                        btnCapNhat.Visible = false;
                        btnXoa.Visible = false;
                        btnLuu.Visible = true;
                        btnHuyBo.Visible = true;

                        ResetInput();

                        txtMaBC.Enabled = true;
                        txtMaBC.BackColor = Color.White; // Đổi màu trắng biểu thị được nhập
                        txtDoAccess(true);

                        dgvBaoCao.ReadOnly = true;
                        dgvBaoCao.Enabled = false;
                        txtMaBC.Focus();
                        break;

                    case "SuaXoa":
                        btnThem.Visible = false;
                        btnCapNhat.Visible = false;
                        btnXoa.Visible = true;
                        btnLuu.Visible = true;
                        btnHuyBo.Visible = true;

                        txtMaBC.Enabled = false;
                        txtMaBC.BackColor = SystemColors.Control;
                        txtDoAccess(true);

                        dgvBaoCao.ReadOnly = true;
                        dgvBaoCao.Enabled = false;
                        break;
                }
            }
            catch { }
        }
        #endregion

        #region SỰ KIỆN NÚT BẤM CHỨC NĂNG

        private void btnThem_Click(object sender, EventArgs e)
        {
            SetState("Them");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBC.Text))
            {
                MessageBox.Show("Vui lòng click chọn một báo cáo từ danh sách dưới lưới trước khi bấm cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetState("SuaXoa");
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            SetState("Default");
            dgvBaoCao.ClearSelection();
            _ = LoadData();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaBC.Text))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn mã báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal dt = decimal.TryParse(txtDoAccessNumeric(txtDoanhThu.Text), out decimal d) ? d : 0;
                int slt = int.TryParse(txtDoAccessNumeric(txtSLThuoc.Text), out int s1) ? s1 : 0;
                int slk = int.TryParse(txtDoAccessNumeric(txtSLKhach.Text), out int s2) ? s2 : 0;

                // GIẢI PHÁP PHÒNG THỦ: Kiểm tra gián tiếp thông qua trạng thái điều khiển của ô Khóa chính (txtMaBC)
                // Nếu ô nhập mã báo cáo đang bị KHÓA (Enabled == false), hành động này BẮT BUỘC phải là cập nhật thông tin (Sửa)
                if (txtMaBC.Enabled == false)
                {
                    if (BaoCaoBLL.Sua(txtMaBC.Text, txtTenBC.Text, cboLoaiBC.Text, txtNguoiTao.Text, "Đã hoàn thành", txtNoiDung.Text, dt, slt, slk))
                    {
                        MessageBox.Show("Cập nhật báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadData();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Ngược lại, nếu ô mã báo cáo đang MỞ (Enabled == true), đây là hành động Thêm mới dữ liệu
                    if (BaoCaoBLL.Them(txtMaBC.Text, txtTenBC.Text, cboLoaiBC.Text, txtNguoiTao.Text, "Đã hoàn thành", txtNoiDung.Text, dt, slt, slk))
                    {
                        MessageBox.Show("Thêm báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadData();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại! Vui lòng kiểm tra lại mã trùng lập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private string txtDoAccessNumeric(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "0";
            // Gỡ bỏ định dạng dấu phân cách phần nghìn nếu hệ thống tự sinh ra khi load lưới
            return value.Replace(".", "").Replace(",", "");
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaBC.Text))
                {
                    MessageBox.Show("Vui lòng chọn báo cáo cần xóa khỏi danh sách!", "Thông báo");
                    return;
                }

                if (MessageBox.Show("Xóa báo cáo này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (BaoCaoBLL.Xoa(txtMaBC.Text))
                    {
                        MessageBox.Show("Xóa thành công!");
                        await LoadData();
                        SetState("Default");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
        }

        private void dgvBaoCao_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Nếu đang thêm mới hoặc đang mở form sửa, chặn không cho click dòng khác đè thông tin dở dang
            if (actionState == "Them" || actionState == "SuaXoa") return;

            try
            {
                var row = dgvBaoCao.Rows[e.RowIndex];
                txtMaBC.Text = row.Cells["MaBC"].Value?.ToString() ?? "";
                txtTenBC.Text = row.Cells["TenBaoCao"].Value?.ToString() ?? "";
                cboLoaiBC.Text = row.Cells["LoaiBaoCao"].Value?.ToString() ?? "";
                txtNguoiTao.Text = row.Cells["NguoiTao"].Value?.ToString() ?? "";
                txtNoiDung.Text = row.Cells["NoiDungTomTat"].Value?.ToString() ?? "";
                txtDoanhThu.Text = row.Cells["DoanhThuDuKien"].Value?.ToString() ?? "0";
                txtSLThuoc.Text = row.Cells["SoLuongThuoc"].Value?.ToString() ?? "0";
                txtSLKhach.Text = row.Cells["SoLuongKhach"].Value?.ToString() ?? "0";

                // Đổ dữ liệu lên nhưng khóa chặt form nhập, đưa giao diện về trạng thái xem tĩnh (Default)
                actionState = "Default";
                txtDoAccess(false);
                txtMaBC.Enabled = false;
                txtMaBC.BackColor = SystemColors.Control;
            }
            catch { }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dgvBaoCao.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0) return;

                SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "BaoCao_DoanhThu.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage pck = new ExcelPackage())
                    {
                        ExcelWorksheet ws = pck.Workbook.Worksheets.Add("BaoCao");
                        ws.Cells["A1"].LoadFromDataTable(dt, true);
                        ws.Cells.AutoFitColumns();
                        pck.SaveAs(new FileInfo(sfd.FileName));
                    }
                    MessageBox.Show("Xuất file Excel thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi Excel: " + ex.Message); }
        }
        #endregion

        
    }
}