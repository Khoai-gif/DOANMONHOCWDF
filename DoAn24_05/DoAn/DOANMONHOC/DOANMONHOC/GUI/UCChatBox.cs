using DOANMONHOC.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UCChatBox : UserControl
    {
        private readonly ChatBLL _chatBll = new ChatBLL();
        public UCChatBox()
        {
            InitializeComponent();
        }

        private async void btnGui_Click(object sender, EventArgs e)
        {
            string userInp = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userInp)) return;


            HienThiTinNhan("Bạn", userInp);
            txtInput.Clear();

            try
            {
                // Gửi yêu cầu sang BLL và chờ kết quả
                string botResponse = await _chatBll.LayPhanHoiTuAI(userInp);

               
                HienThiTinNhan("Dược sĩ AI", botResponse);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public async void NhanAnhVaTuVan(string base64Image)
        {
            HienThiTinNhan("Hệ thống", "Đang phân tích hình ảnh từ Camera...");

            try
            {
                // Gọi BLL xử lý ảnh
                string ketQua = await _chatBll.TuVanQuaHinhAnh(base64Image);
                HienThiTinNhan("Dược sĩ AI", ketQua);
            }
            catch (Exception ex)
            {
                HienThiTinNhan("Lỗi", ex.Message);
            }
        }


        private void HienThiTinNhan(string tacGia, string noiDung)
        {

            rtbChat.AppendText($"{tacGia}: {noiDung}{Environment.NewLine}");
            rtbChat.AppendText("-----------------------------------" + Environment.NewLine);


            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret();
        }

    }
}
