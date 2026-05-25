using DOANMONHOC.BLL;
using System;
using System.Data;
using System.Threading.Tasks; // Cần thiết cho Task
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_TB : UserControl
    {
        public UC_TB()
        {
            InitializeComponent();
            this.Load += async (s, e) => await InitializeDataAsync();
            DgvTb.Dock = DockStyle.Fill;
            // Tự động giãn đều tất cả các cột cho vừa khít chiều rộng của DataGridView
            DgvTb.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task InitializeDataAsync()
        {
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                // Tải dữ liệu trên luồng nền
                DataTable dt = await Task.Run(() => TBBLL.GetList());

                // Nếu bạn gõ "this." và không thấy DgvDonThuoc gợi ý, 
                // hãy kiểm tra lại mục (Name) trong phần Properties của Designer.
                if (dt != null && dt.Rows.Count > 0)
                {
                    DgvTb.DataSource = dt;
                    // Cho phép nội dung tự xuống dòng
                    // Đặt vào sau khi gán DataSource cho gridView
                    DgvTb.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                else
                {
                    this.DgvTb.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hệ thống gặp sự cố: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}