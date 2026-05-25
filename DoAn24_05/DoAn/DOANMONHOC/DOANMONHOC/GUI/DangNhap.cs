using DOANMONHOC.BLL;
using DOANMONHOC.Models;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();

            TxtMatKhau.Text = "🔒 Mật khẩu";
            TxtMatKhau.UseSystemPasswordChar = false;
            TxtTaiKhoan.Text = "👤 Tài khoản";

            TxtMatKhau.Enter += TxtMatKhau_Enter;
            TxtMatKhau.Leave += TxtMatKhau_Leave;
            TxtTaiKhoan.Enter += TxtTaiKhoan_Enter;
            TxtTaiKhoan.Leave += TxtTaiKhoan_Leave;

            LblStatus.Visible = false;
        }

        private void BtnQuenMK_Click(object sender, EventArgs e)
        {
            QuenMK frm = new();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        #region XỬ LÝ GIAO DIỆN (PLACEHOLDER)
        private void TxtMatKhau_Enter(object? sender, EventArgs e)
        {
            if (TxtMatKhau.Text == "🔒 Mật khẩu")
            {
                TxtMatKhau.Text = "";
                TxtMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void TxtMatKhau_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMatKhau.Text))
            {
                TxtMatKhau.Text = "🔒 Mật khẩu";
                TxtMatKhau.UseSystemPasswordChar = false;
            }
        }

        private void TxtTaiKhoan_Enter(object? sender, EventArgs e)
        {
            if (TxtTaiKhoan.Text == "👤 Tài khoản") { TxtTaiKhoan.Text = ""; }
        }

        private void TxtTaiKhoan_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTaiKhoan.Text)) { TxtTaiKhoan.Text = "👤 Tài khoản"; }
        }
        #endregion

        #region XỬ LÝ ĐĂNG NHẬP
        private async void BtnXacNhan_Click(object sender, EventArgs e)
        {
            LblStatus.Visible = true;
            LblStatus.Text = "Đang kiểm tra hệ thống...";
            LblStatus.ForeColor = Color.Blue;
            BtnXacNhan.Enabled = false;

            string username = TxtTaiKhoan.Text.Trim();
            string password = TxtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(username) || username == "👤 Tài khoản" ||
                string.IsNullOrEmpty(password) || password == "🔒 Mật khẩu")
            {
                LblStatus.Text = "Vui lòng nhập tài khoản và mật khẩu!";
                LblStatus.ForeColor = Color.Red;
                BtnXacNhan.Enabled = true;
                return;
            }

            if (!chkXacNhan.Checked)
            {
                LblStatus.Text = "Vui lòng tích vào ô xác nhận!";
                LblStatus.ForeColor = Color.Orange;
                BtnXacNhan.Enabled = true;
                return;
            }

            try
            {
                bool isSuccess = await Task.Run(() => NhanVienBLL.KiemTraDangNhap(username, password));

                if (isSuccess)
                {
                    LblStatus.Text = "Đăng nhập thành công!";
                    LblStatus.ForeColor = Color.Green;

                    DataTable dt = NhanVienBLL.GetByUser(username);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];

                        // ĐÃ SỬA: Map chuẩn xác theo tên cột hiển thị trong Database SQL của bạn
                        UserSession.MaNV = row["TenDangNhap"]?.ToString()?.Trim() ?? "";
                        UserSession.TenNV = row["ChucVu"]?.ToString()?.Trim() ?? "Người dùng";

                        // ĐÃ SỬA: Thêm .Trim() để triệt tiêu mọi khoảng trắng ẩn từ cơ sở dữ liệu
                        UserSession.Quyen = row["Quyen"]?.ToString()?.Trim() ?? "";

                        string tenHienThi = UserSession.TenNV;

                        TrangChu mainForm = new(tenHienThi);
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi: Không tìm thấy dữ liệu nhân viên!");
                        BtnXacNhan.Enabled = true;
                    }
                }
                else
                {
                    TxtMatKhau.Clear();
                    TxtMatKhau.Focus();
                    LblStatus.Text = "Tài khoản hoặc mật khẩu không đúng!";
                    LblStatus.ForeColor = Color.Red;
                    BtnXacNhan.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
                BtnXacNhan.Enabled = true;
            }
        }

        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            QuenMK formDK = new();
            this.Hide();
            formDK.ShowDialog();
            this.Show();
        }
        #endregion

        private void TxtMatKhau_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}