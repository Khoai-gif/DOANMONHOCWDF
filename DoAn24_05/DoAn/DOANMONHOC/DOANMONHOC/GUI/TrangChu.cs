#nullable disable
using DOANMONHOC.GUI;
using DOANMONHOC.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DOANMONHOC
{
    public partial class TrangChu : Form
    {
        private readonly string tenNV;
        private readonly Color _buttonNormalColor = Color.FromArgb(70, 130, 180);
        private readonly Color _buttonHoverColor = Color.FromArgb(100, 149, 237);
        private readonly Color _buttonExitNormalColor = Color.FromArgb(220, 20, 60);
        private readonly Color _buttonExitHoverColor = Color.FromArgb(250, 50, 90);

        public TrangChu(string tenNV)
        {
            InitializeComponent();
            this.tenNV = tenNV;
            ApplyButtonStyles();
            PhanQuyenGiaoDien(); // Gọi phân quyền ngay khi khởi tạo form
            ShowUserControl(new UC_TrangChu(this.tenNV));
        }

        private void ApplyButtonStyles()
        {
            // Áp dụng hiệu ứng hover cho tất cả nút
            Button[] allButtons = { BtnTrangChu, BtnKhachHang, BtnDonThuoc, BtnNhanVien,
                                    BtnBaoCao, BtnCaLamViec, BtnKho, BtnHoaDon, BtnDuDoan, BtnDangXuat };

            foreach (var btn in allButtons)
            {
                btn.Cursor = Cursors.Hand;

                if (btn.Name == "BtnDangXuat")
                {
                    btn.MouseEnter += (s, e) => btn.BackColor = _buttonExitHoverColor;
                    btn.MouseLeave += (s, e) => btn.BackColor = _buttonExitNormalColor;
                }
                else
                {
                    btn.MouseEnter += (s, e) => btn.BackColor = _buttonHoverColor;
                    btn.MouseLeave += (s, e) => btn.BackColor = _buttonNormalColor;
                }
            }
        }

        private void ShowUserControl(UserControl uc)
        {
            PnlHome.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            PnlHome.Controls.Add(uc);
            uc.BringToFront();
        }

        private void BtnTrangChu_Click(object sender, EventArgs e) => ShowUserControl(new UC_TrangChu(tenNV));
        private void BtnKhachHang_Click(object sender, EventArgs e) => ShowUserControl(new UC_KhachHang());
        private void BtnDonThuoc_Click(object sender, EventArgs e) => ShowUserControl(new UC_DonThuoc());
        private void BtnNhanVien_Click(object sender, EventArgs e) => ShowUserControl(new UC_NhanVien());
        private void BtnBaoCao_Click(object sender, EventArgs e) => ShowUserControl(new UC_BaoCao());
        private void BtnCaLamViec_Click(object sender, EventArgs e) => ShowUserControl(new UC_CaLamViec());
        private void BtnKho_Click(object sender, EventArgs e) => ShowUserControl(new UC_Kho());

        public override bool Equals(object? obj)
        {
            return obj is TrangChu chu && tenNV == chu.tenNV;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(tenNV);
        }

        private void TrangChu_Load(object sender, EventArgs e)
        {
            PhanQuyenGiaoDien();
        }

        private void PhanQuyenGiaoDien()
        {
            // Kiểm tra an toàn xem dữ liệu session có trống hay không
            if (string.IsNullOrWhiteSpace(UserSession.Quyen)) return;

            // Loại bỏ khoảng trắng thừa và ép toàn bộ chuỗi về chữ thường để loại bỏ lỗi hoa/thường
            string quyenHienTai = UserSession.Quyen.Trim().ToLower();

            // So sánh chính xác tuyệt đối với chuỗi viết thường "user"
            if (quyenHienTai == "user")
            {
                // Khóa các chức năng quản trị đối với quyền User
                BtnNhanVien.Visible = false;
                BtnBaoCao.Visible = false;
                BtnCaLamViec.Visible = false;
            }
            else
            {
                // Nếu là Admin hoặc quyền khác, đảm bảo các nút được kích hoạt lại bình thường
                BtnNhanVien.Visible = true;
                BtnBaoCao.Visible = true;
                BtnCaLamViec.Visible = true;
            }
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Xóa thông tin phiên làm việc cũ khi đăng xuất
                UserSession.MaNV = "";
                UserSession.TenNV = "";
                UserSession.Quyen = "";

                DangNhap frmLogin = new();
                frmLogin.Show();
                Form parentForm = this.FindForm();
                if (parentForm != null)
                {
                    parentForm.Close();
                }
            }
        }

        private void BtnHoaDon_Click(object sender, EventArgs e)
        {
            PnlHome.Controls.Clear();
            frmHoaDon frm = new frmHoaDon();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            PnlHome.Controls.Add(frm);
            frm.Show();
        }

        private void BtnDuDoan_Click(object sender, EventArgs e)
        {
            PnlHome.Controls.Clear();
            frmTroLyAI frm = new()
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            PnlHome.Controls.Add(frm);
            frm.Show();
        }
    }
}