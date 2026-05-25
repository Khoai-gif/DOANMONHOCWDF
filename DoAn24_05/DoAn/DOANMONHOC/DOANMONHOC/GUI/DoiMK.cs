using DOANMONHOC.DAL;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class DoiMK : Form
    {
        // Thêm readonly ở đây để fix cảnh báo
        private readonly string _email;

        public DoiMK(string emailNhanDuoc)
        {
            InitializeComponent();
            this._email = emailNhanDuoc; // Gán lần duy nhất tại đây
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            string mkMoi = TxtMatKhauMoi.Text.Trim();
            string xacNhan = TxtXacNhanMK.Text.Trim();

            if (string.IsNullOrEmpty(mkMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                return;
            }

            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            try
            {
                string sql = "UPDATE NhanVien SET MatKhau = @mk WHERE Email = @email";

                SqlParameter[] param = [
                    new("@mk", mkMoi),
                    new("@email", _email)
                ];

                if (DataProvider.Instance.ExecuteNonQuery(sql, param) > 0)
                {
                    MessageBox.Show("Đổi mật khẩu thành công! Hãy đăng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản với Email này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}