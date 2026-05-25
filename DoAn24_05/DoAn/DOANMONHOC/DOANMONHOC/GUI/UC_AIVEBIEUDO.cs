using DOANMONHOC.BLL;
using DOANMONHOC.DAL;
using DOANMONHOC.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_AIVEBIEUDO : UserControl
    {
        private readonly AIService _aiService = new();
        private readonly ThongKeRepository _repo = new();

        public UC_AIVEBIEUDO()
        {
            InitializeComponent();
            // Đảm bảo ẩn biểu đồ ngay từ khi load
            cartesianChart1.Visible = false;
        }

        private async void BtnGui_Click(object sender, EventArgs e)
        {
            // Kiểm tra null an toàn cho TextBox
            string cauHoi = TxtNhapDL.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(cauHoi)) return;

            lstBoxChat.Items.Add($"Bạn: {cauHoi}");
            TxtNhapDL.Clear();

            try
            {
                // Gọi AI xử lý - Hãy đảm bảo đã đổi sang API Gemini miễn phí
                string traLoi = await _aiService.GuiCauHoiToiAI(cauHoi);

                // Hiển thị câu trả lời (phòng hờ traLoi bị null)
                lstBoxChat.Items.Add($"Robot: {traLoi ?? "Không có phản hồi"}");
                lstBoxChat.SelectedIndex = lstBoxChat.Items.Count - 1;

                // Kiểm tra từ khóa từ AI để bật biểu đồ
                if (!string.IsNullOrEmpty(traLoi) && traLoi.Contains("VE_BIEU_DO", StringComparison.OrdinalIgnoreCase))
                {
                    HienThiBieuDo();
                }
            }
            catch (Exception ex)
            {
                // Thay vì văng lỗi, chỉ hiển thị thông báo trong chat
                lstBoxChat.Items.Add($"Lỗi hệ thống: {ex.Message}");
            }
        }

        private void HienThiBieuDo()
        {
            try
            {   
                var data = _repo.LayDoanhThuTheoThang();
                if (data == null || !data.Any())
                {
                    lstBoxChat.Items.Add("Hệ thống: Không tìm thấy dữ liệu doanh thu.");
                    lstBoxChat.SelectedIndex = lstBoxChat.Items.Count - 1;
                    return;
                }

                // ĐÃ SỬA: Ép kiểu thô (double) trực tiếp từ x.DoanhThu, loại bỏ đoạn check dính toán tử ! gây lỗi
                cartesianChart1.Series = new ISeries[] {
                    new LineSeries<double> {
                        Values = data.Select(x => (double)x.DoanhThu).ToArray(),
                        Name = "Doanh thu"
                    }
                };

                cartesianChart1.XAxes = new Axis[] {
                    new Axis { Labels = data.Select(x => $"T{x.Thang}").ToArray() }
                };

                // Sau khi nạp xong mới cho hiện biểu đồ
                cartesianChart1.Visible = true;
                cartesianChart1.BringToFront();
            }
            catch (Exception ex)
            {
                // Đưa thông báo lỗi database vào ô chat thay vì bắn MessageBox lỗi hệ thống
                lstBoxChat.Items.Add("Hệ thống: Kết nối cơ sở dữ liệu thất bại.");
                lstBoxChat.Items.Add($"[Chi tiết]: {ex.Message}");
                lstBoxChat.SelectedIndex = lstBoxChat.Items.Count - 1;
            }
        }

        private void BtnQuayLai_Click(object sender, EventArgs e)
        {
            if (this.Parent is Panel parentContainer)
            {
                parentContainer.Controls.Clear();
                UC_TrangChu home = new() { Dock = DockStyle.Fill };
                parentContainer.Controls.Add(home);
            }
        }
    }
}