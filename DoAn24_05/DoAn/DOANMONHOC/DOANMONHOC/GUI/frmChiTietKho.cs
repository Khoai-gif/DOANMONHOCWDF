#nullable disable

using DOANMONHOC.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static OpenTK.Graphics.OpenGL.GL;

namespace DOANMONHOC.GUI
{
    public partial class frmChiTietKho : Form
    {
        public bool isAddMode = true;
        public string maLoCanSua = "";
        public frmChiTietKho()
        {
            InitializeComponent();
        }
        void LoadThuoc()
        {
            try
            {
                string sql = "SELECT MaThuoc, TenThuoc FROM Thuoc";
                DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
                cboThuoc.DataSource = dt;
                cboThuoc.DisplayMember = "TenThuoc";
                cboThuoc.ValueMember = "MaThuoc";
                cboThuoc.SelectedIndex = -1;
            }
            catch
            { }
        }
        void LoadNCC()
        {
            try
            {
                string sql = "SELECT MaNCC, TenNCC FROM NhaCungCap";
                DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
                cboNCC.DataSource = dt;
                cboNCC.DisplayMember = "TenNCC";
                cboNCC.ValueMember = "MaNCC";
                cboNCC.SelectedIndex = -1;
            }
            catch { }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATE ĐẦU VÀO
                string maLo = txtMaLo.Text.Trim();
                if (string.IsNullOrEmpty(maLo))
                {
                    MessageBox.Show("Vui lòng nhập Mã lô!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaLo.Focus();
                    return;
                }

                string maThuoc = cboThuoc.SelectedValue?.ToString() ?? "";
                if (string.IsNullOrEmpty(maThuoc))
                {
                    MessageBox.Show("Vui lòng chọn Thuốc từ danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNCC = cboNCC.SelectedValue?.ToString() ?? "";
                if (string.IsNullOrEmpty(maNCC))
                {
                    MessageBox.Show("Vui lòng chọn Nhà cung cấp từ danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int soLuong;
                if (!int.TryParse(txtSoLuong.Text, out soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    return;
                }

                decimal giaNhap; if (!decimal.TryParse(txtGiaNhap.Text, out giaNhap) || giaNhap <= 0)
                {
                    MessageBox.Show("Giá nhập phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaNhap.Focus();
                    return;
                }

                DateTime nsx = dtpNSX.Value;
                DateTime hsd = dtpHSD.Value;

                if (nsx >= hsd)
                {
                    MessageBox.Show("Ngày sản xuất phải trước Hạn sử dụng!", "Lỗi Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string sql = "";

                // CHIA NHÁNH LOGIC: THÊM MỚI HAY SỬA?
                if (isAddMode)
                {
                    // Check trùng mã lô
                    string checkSQL = $"SELECT COUNT(*) FROM Kho WHERE MaLo = '{maLo}'";
                    int exists = Convert.ToInt32(DataProvider.Instance.ExecuteQuery(checkSQL).Rows[0][0]);
                    if (exists > 0)
                    {
                        MessageBox.Show("Mã lô này đã tồn tại! Vui lòng nhập mã khác.", "Lỗi Trùng Lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMaLo.Focus();
                        return;
                    }

                    if (hsd <= DateTime.Now)
                    {
                        MessageBox.Show("Lô thuốc này đã hết hạn, không thể nhập kho!", "Lỗi Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    sql = string.Format(
                        "INSERT INTO Kho(MaLo, MaThuoc, SoLuongTon, NgaySanXuat, NgayHetHan, GiaNhap, MaNCC) " +
                        "VALUES('{0}', '{1}', {2}, '{3}', '{4}', {5}, '{6}')",
                        maLo, maThuoc, soLuong, nsx.ToString("yyyy-MM-dd"), hsd.ToString("yyyy-MM-dd"), giaNhap, maNCC
                    );
                }
                else
                {
                    // Update dữ liệu (Đã bổ sung cột SoLuongTon)
                    string sqlMaNCC = string.IsNullOrEmpty(maNCC) ? "NULL" : $"'{maNCC}'";
                    sql = $@"
                    UPDATE Kho SET 
                        MaThuoc = '{maThuoc}',
                        SoLuongTon = {soLuong},
                        NgaySanXuat = '{nsx:yyyy-MM-dd}',
                        NgayHetHan = '{hsd:yyyy-MM-dd}',
                        GiaNhap = {giaNhap},
                        MaNCC = {sqlMaNCC}
                    WHERE MaLo = '{maLo}'";
                }

                // THỰC THI SQL
                if (DataProvider.Instance.ExecuteNonQuery(sql) > 0)
                {
                    MessageBox.Show(isAddMode ? "Nhập kho thành công!" : "Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
             

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChiTietKho_Load(object sender, EventArgs e)
        {
            LoadThuoc(); // Nạp dữ liệu danh sách thuốc vào ComboBox
            LoadNCC();   // Nạp dữ liệu nhà cung cấp vào ComboBox

            // NẾU LÀ CHẾ ĐỘ SỬA -> Đổ dữ liệu cũ lên các ô nhập liệu
            if (isAddMode == false)
            {
                txtMaLo.Text = maLoCanSua;
                txtMaLo.ReadOnly = true; // Khóa luôn ô Mã Lô, vì khóa chính không được sửa

                // Truy vấn dữ liệu cũ từ Database dựa vào maLoCanSua
                string sql = $"SELECT * FROM Kho WHERE MaLo = '{maLoCanSua}'";
                DataTable dt = DataProvider.Instance.ExecuteQuery(sql);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtSoLuong.Text = row["SoLuongTon"].ToString();
                    txtGiaNhap.Text = row["GiaNhap"].ToString();
                    cboThuoc.SelectedValue = row["MaThuoc"].ToString();
                    cboNCC.SelectedValue = row["MaNCC"].ToString();
                    dtpNSX.Value = Convert.ToDateTime(row["NgaySanXuat"]);
                    dtpHSD.Value = Convert.ToDateTime(row["NgayHetHan"]);
                }
            }
        }

        private void btnNhapLai_Click(object sender, EventArgs e)
        {
            if (isAddMode)
            {
                txtMaLo.Clear();
                txtMaLo.ReadOnly = false;
            }
            txtSoLuong.Clear();
            txtGiaNhap.Clear();
            cboThuoc.SelectedIndex = -1;
            cboNCC.SelectedIndex = -1;
            dtpNSX.Value = DateTime.Now;
            dtpHSD.Value = DateTime.Now.AddYears(1);
            txtMaLo.Focus();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {

        }
    }
}
