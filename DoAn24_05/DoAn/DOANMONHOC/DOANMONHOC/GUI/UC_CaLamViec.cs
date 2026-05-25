#nullable disable

using DOANMONHOC.BLL;
using OfficeOpenXml; // Sử dụng EPPlus 4.5.3.3
using System;
using System.Data;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_CaLamViec : UserControl
    {
        private string actionState = "Default";

        public UC_CaLamViec()
        {
            InitializeComponent();
            DvgCaLamViec.Dock = DockStyle.Fill;
            // Tự động giãn đều tất cả các cột cho vừa khít chiều rộng của DataGridView
            DvgCaLamViec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            try
            {
                this.Load += async (s, e) =>
                {
                    await LoadDataAsync();
                    SetState("Default");
                   
                };


                txtTimKiem.TextChanged += async (s, e) => await TimKiemAsync();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khởi tạo: " + ex.Message); }
        }

        #region XỬ LÝ DỮ LIỆU
        private async Task TimKiemAsync()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                if (string.IsNullOrEmpty(keyword) || keyword == "🔍 Tìm kiếm")
                {
                    await LoadDataAsync();
                    return;
                }

                DataTable dt = await Task.Run(() => CaLamViecBLL.TimKiem(keyword));
                this.DvgCaLamViec.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        public async Task LoadDataAsync()
        {
            try
            {
                DataTable dt = await Task.Run(() => CaLamViecBLL.GetList());
                this.DvgCaLamViec.DataSource = dt;
            }
            catch { }
        }

        private void ResetInput()
        {
            txtMaCa.Clear(); txtTenCa.Clear(); txtSoNhanVien.Text = "0";
            txtTrangThai.Text = "Chờ"; txtTanSuat.Clear();
            txtGioBD.Clear(); txtGioKT.Clear();
            if (cboLoaiCa.Items.Count > 0) cboLoaiCa.SelectedIndex = 0;
            if (cboDinhKy.Items.Count > 0) cboDinhKy.SelectedIndex = 0;
            dtpNgayApDung.Value = DateTime.Now;
        }


        private void txtDoAccess(bool allow)
        {
            txtTenCa.Enabled = allow;
            txtSoNhanVien.Enabled = allow;
            txtTrangThai.Enabled = allow;
            txtTanSuat.Enabled = allow;
            txtGioBD.Enabled = allow;
            txtGioKT.Enabled = allow;
            cboLoaiCa.Enabled = allow;
            cboDinhKy.Enabled = allow;
            dtpNgayApDung.Enabled = allow;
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
                        btnSua.Visible = true;
                        btnXoa.Visible = true;
                        btnLuu.Visible = false;
                        btnHuyBo.Visible = false;

                        txtMaCa.Enabled = false;
                        txtMaCa.BackColor = SystemColors.Control; // Đổi màu xám biểu thị đang khóa
                        txtDoAccess(false); // Khóa hoàn toàn ô nhập thông tin chi tiết

                        DvgCaLamViec.ReadOnly = true;
                        DvgCaLamViec.Enabled = true; // Mở lưới cho phép chọn dòng
                        ResetInput();
                        break;

                    case "Them":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = false;
                        btnLuu.Visible = true;
                        btnHuyBo.Visible = true;

                        ResetInput();

                        txtMaCa.Enabled = true; // Mở khóa nhập mã ca mới
                        txtMaCa.BackColor = Color.White; // Đổi màu trắng biểu thị được nhập
                        txtDoAccess(true);

                        DvgCaLamViec.ReadOnly = true;
                        DvgCaLamViec.Enabled = false;
                        txtMaCa.Focus();
                        break;

                    case "SuaXoa":
                        btnThem.Visible = false;
                        btnSua.Visible = false;
                        btnXoa.Visible = true;
                        btnLuu.Visible = true;
                        btnHuyBo.Visible = true;

                        txtMaCa.Enabled = false; // Khóa chính tuyệt đối không được phép chỉnh sửa
                        txtMaCa.BackColor = SystemColors.Control;
                        txtDoAccess(true); // Mở khóa cho phép chỉnh sửa thông tin chi tiết

                        DvgCaLamViec.ReadOnly = true;
                        DvgCaLamViec.Enabled = false; // Khóa lưới để tập trung sửa dòng hiện tại
                        break;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi giao diện: " + ex.Message); }
        }
        #endregion

        #region TIMER
        private async void timer1_Tick(object sender, EventArgs e)
        {
            // Chỉ tự động tải lại dữ liệu khi hệ thống đang ở trạng thái xem mặc định để tránh mất dữ liệu đang nhập dở
            if (actionState == "Default") await LoadDataAsync();
        }

        
        #endregion

        #region SỰ KIỆN NÚT BẤM CHỨC NĂNG

        private void btnThem_Click(object sender, EventArgs e) => SetState("Them");

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCa.Text))
            {
                MessageBox.Show("Vui lòng click chọn một ca làm việc từ danh sách dưới lưới trước khi bấm cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetState("SuaXoa"); // Chuyển giao diện sang trạng thái cho phép sửa thông tin
        }

        private async void btnHuyBo_Click(object sender, EventArgs e)
        {
            SetState("Default");
            DvgCaLamViec.ClearSelection();
            await LoadDataAsync();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaCa.Text))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn mã ca làm việc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int.TryParse(txtSoNhanVien.Text, out int maxNV);

                if (!TimeSpan.TryParse(txtGioBD.Text, out TimeSpan bd)) throw new Exception("Giờ bắt đầu sai định dạng (HH:mm)!");
                if (!TimeSpan.TryParse(txtGioKT.Text, out TimeSpan kt)) throw new Exception("Giờ kết thúc sai định dạng (HH:mm)!");


                if (txtMaCa.Enabled == false)
                {
                    if (CaLamViecBLL.Sua(txtMaCa.Text, txtTenCa.Text, bd, kt,
                        txtTrangThai.Text, cboLoaiCa.Text, cboDinhKy.Text,
                        maxNV, txtTanSuat.Text, dtpNgayApDung.Value))
                    {
                        MessageBox.Show("Cập nhật thông tin ca làm việc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật ca làm việc thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Ngược lại, nếu ô mã đang MỞ (Enabled == true), đây là hành động Thêm mới dữ liệu
                    if (CaLamViecBLL.Them(txtMaCa.Text, txtTenCa.Text, bd, kt,
                        txtTrangThai.Text, cboLoaiCa.Text, cboDinhKy.Text,
                        maxNV, txtTanSuat.Text, dtpNgayApDung.Value))
                    {
                        MessageBox.Show("Thêm ca làm việc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        SetState("Default");
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại! Vui lòng kiểm tra lại mã trùng lặp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaCa.Text))
                {
                    MessageBox.Show("Vui lòng chọn ca làm việc cần xóa khỏi danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Xác nhận xóa ca này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (CaLamViecBLL.Xoa(txtMaCa.Text))
                    {
                        MessageBox.Show("Đã xóa ca làm việc thành công!");
                        await LoadDataAsync();
                        SetState("Default");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
        }
        #endregion

        #region SỰ KIỆN BẢNG & EXCEL
        private void DvgCaLamViec_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Chặn sự kiện chọn dòng khác khi đang nhập Thêm hoặc đang sửa đổi dở dang
            if (actionState == "Them" || actionState == "SuaXoa") return;

            try
            {
                var row = DvgCaLamViec.Rows[e.RowIndex];

                txtMaCa.Text = row.Cells["MaCa"].Value?.ToString() ?? "";
                txtTenCa.Text = row.Cells["TenCa"].Value?.ToString() ?? "";
                txtSoNhanVien.Text = row.Cells["SoMaxNhanVien"].Value?.ToString() ?? "0";
                txtTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Chờ";
                cboLoaiCa.Text = row.Cells["LoaiCa"].Value?.ToString() ?? "";
                cboDinhKy.Text = row.Cells["DinhKy"].Value?.ToString() ?? "";
                txtTanSuat.Text = row.Cells["TanSuat"].Value?.ToString() ?? "";

                if (row.Cells["NgayApDung"].Value != null && row.Cells["NgayApDung"].Value != DBNull.Value)
                    dtpNgayApDung.Value = Convert.ToDateTime(row.Cells["NgayApDung"].Value);

                if (row.Cells["GioBatDau"].Value != null && row.Cells["GioBatDau"].Value != DBNull.Value)
                    txtGioBD.Text = ((TimeSpan)row.Cells["GioBatDau"].Value).ToString(@"hh\:mm");

                if (row.Cells["GioKetThuc"].Value != null && row.Cells["GioKetThuc"].Value != DBNull.Value)
                    txtGioKT.Text = ((TimeSpan)row.Cells["GioKetThuc"].Value).ToString(@"hh\:mm");

                // Đổ dữ liệu lên xem nhưng giữ nguyên trạng thái các TextBox bị khóa (Default)
                actionState = "Default";
                txtDoAccess(false);
                txtMaCa.Enabled = false;
                txtMaCa.BackColor = SystemColors.Control;
            }
            catch { }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = DvgCaLamViec.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "BaoCaoCaLamViec.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (ExcelPackage pck = new ExcelPackage())
                    {
                        ExcelWorksheet ws = pck.Workbook.Worksheets.Add("CaLamViec");
                        ws.Cells["A1"].LoadFromDataTable(dt, true);
                        ws.Cells.AutoFitColumns();
                        pck.SaveAs(new FileInfo(sfd.FileName));
                    }
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi Excel: " + ex.Message); }
            }
        }
        #endregion

        private void timer2_Tick_1(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}