using DOANMONHOC.DAL;
using DOANMONHOC.GUI;
using Sunny.UI;
using System;
using System.Data;
using System.Windows.Forms;

namespace DOANMONHOC
{
    public partial class QuenMK : Form
    {
        // Biến lưu mã OTP để so sánh
        private string randomOTP = "";

        public QuenMK()
        {
            InitializeComponent();
        }

        // 1. Sự kiện Gửi mã
        private void BtnGuiMa_Click_1(object sender, EventArgs e)
        {
            string email = TxtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập Email để nhận mã!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // --- BƯỚC KIỂM TRA QUAN TRỌNG: Kiểm tra email có trong DB không ---
                // Chúng ta sử dụng hàm GetByEmail trong DAL để kiểm tra
                DataTable dt = NhanVienDAL.GetByEmail(email);

                // Nếu DataTable rỗng, nghĩa là email này chưa được đăng ký cho bất kỳ nhân viên nào
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Email này chưa được đăng ký tài khoản trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --- Nếu tồn tại thì mới tiến hành gửi OTP ---
                Random rd = new();
                randomOTP = rd.Next(100000, 999999).ToString();

                HelpersDAL.SendOTP(email, randomOTP);

                MessageBox.Show("Mã xác thực đã được gửi vào Email của bạn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Sự kiện Xác nhận mã OTP và Chuyển Form
        private void BtnXacNhan_Click_1(object sender, EventArgs e)
        {
            string userOTP = TxtOTP.Text.Trim();

            if (userOTP == randomOTP && !string.IsNullOrEmpty(randomOTP))
            {
                MessageBox.Show("Xác thực thành công!", "Thông báo");

                string emailNguoiDung = TxtEmail.Text.Trim();

                // 1. Khởi tạo form Đổi mật khẩu
                DoiMK frm = new(emailNguoiDung);

                // 2. Ẩn form Quên mật khẩu hiện tại đi
                this.Hide();

                // 3. Mở form Đổi mật khẩu theo dạng Dialog
                // Chương trình sẽ "dừng" lại ở dòng này cho đến khi bạn đóng form DoiMK
                frm.ShowDialog();

                // 4. Sau khi form DoiMK đóng, đóng luôn form QuenMK này để giải phóng bộ nhớ
                this.Close();
            }
            else
            {
                MessageBox.Show("Mã OTP không chính xác!", "Lỗi");
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}