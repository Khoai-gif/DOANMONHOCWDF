#nullable disable

using AForge.Video;
using AForge.Video.DirectShow;
using DOANMONHOC.BLL;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_NhanDien : UserControl
    {
        private static readonly ThuocBLL thuocBLL = new();
        private readonly ThuocBLL thuocBll = thuocBLL;

       
        public event Action<DataTable>? OnRecognitionFinished;
        public event Action<string>? OnRequestChatAI;

        private FilterInfoCollection? filterInfoCollection;
        private VideoCaptureDevice? videoCaptureDevice;
        private readonly ThuocBLL bll = thuocBLL;

        private readonly string API_KEY_ROBO = "OZl8bIPsk440n7Dg5HF6";
        private readonly string MODEL_ENDPOINT = "prj-thuoc-tt/11";

        public UC_NhanDien()
        {
            InitializeComponent();
         
        }

        public void HienThiThuVienAnh(string maThuoc)
        {
            flpAnhs.Controls.Clear();
            DataTable dtAnh = thuocBll.GetHinhAnh(maThuoc);

            foreach (DataRow row in dtAnh.Rows)
            {
                // FIX 3: Kiểm tra null an toàn
                string fileName = row["DuongDanAnh"]?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(fileName)) continue;

                string path = Path.Combine(Application.StartupPath, "Images", fileName);

                if (File.Exists(path))
                {
                    PictureBox p = new()
                    {
                        Width = 80,
                        Height = 80,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Image = Image.FromFile(path)
                    };

                    p.Click += (s, e) => { picHinhAnh.Image = p.Image; };
                    flpAnhs.Controls.Add(p);
                }
            }
        }

        #region CAMERA LOGIC

        private void BtnBatCam_Click(object sender, EventArgs e)
        {
            if (videoCaptureDevice == null || !videoCaptureDevice.IsRunning)
            {
                filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (filterInfoCollection.Count == 0) return;

                videoCaptureDevice = new VideoCaptureDevice(filterInfoCollection[0].MonikerString);
                videoCaptureDevice.NewFrame += (s, ev) =>
                {
                    // Giải phóng bộ nhớ ảnh cũ
                    var oldImage = picHinhAnh.Image;
                    picHinhAnh.Image = (Bitmap)ev.Frame.Clone();
                    oldImage?.Dispose();
                };
                videoCaptureDevice.Start();
                btnBatCam.Text = "Tắt Camera";
            }
            else
            {
                StopCamera();
                btnBatCam.Text = "Mở Camera";
            }
        }

        public void StopCamera()
        {
            if (videoCaptureDevice != null && videoCaptureDevice.IsRunning)
            {
                videoCaptureDevice.SignalToStop();
                videoCaptureDevice = null;
                picHinhAnh.Image = null;
            }
        }
        #endregion

        #region NHẬN DIỆN LOGIC
        private async void BtnNhanDien_Click_1(object sender, EventArgs e)
        {
            if (picHinhAnh.Image == null)
            {
                MessageBox.Show("Vui lòng bật camera và đưa thuốc trước ống kính!");
                return;
            }

            try
            {
                // 1. Chụp ảnh hiện tại (Clone để tránh lỗi tranh chấp Camera)
                Bitmap currentFrame = (Bitmap)picHinhAnh.Image.Clone();
                string base64Image = ImageToBase64(currentFrame);


                string? label = await CallRoboflowAPI(base64Image);

                if (!string.IsNullOrEmpty(label))
                {
                    // 3. Lấy thông tin thuốc từ DB qua BLL 
                    DataTable dtResult = bll.LayThongTinThuocNhanDien(label);

                    if (dtResult != null && dtResult.Rows.Count > 0)
                    {
                        // --- PHẦN LƯU VÀO BẢNG HinhAnhThuoc ---
                        string maThuoc = dtResult.Rows[0]["MaThuoc"].ToString();

                        // Tạo tên file duy nhất: MaThuoc_ThoiGian.jpg
                        string fileName = $"{maThuoc}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                        string folderPath = Path.Combine(Application.StartupPath, "Images");

                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        string filePath = Path.Combine(folderPath, fileName);

                        // Lưu file vào thư mục Images của Project
                        currentFrame.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                        // Gọi BLL để INSERT vào bảng HinhAnhThuoc trong SQL
                        // Hàm này sẽ dùng câu lệnh: INSERT INTO HinhAnhThuoc (MaThuoc, DuongDanAnh) VALUES (...)
                        bll.LuuAnhVaoDB(maThuoc, fileName);
                        // --------------------------------------

                        // 4. Cập nhật giao diện
                        OnRecognitionFinished?.Invoke(dtResult); // Đẩy dữ liệu sang trang danh sách

                        // Nếu có FlowLayoutPanel bên dưới, nạp lại ảnh mới luôn
                        HienThiThuVienAnh(maThuoc);

                        MessageBox.Show($"Nhận diện: {label}\nĐã lưu ảnh mẫu vào Database!", "Thành công");
                    }
                    else
                    {
                        HandleFailure(base64Image, label);
                    }
                }
                else
                {
                    HandleFailure(base64Image, "Không xác định");
                }
                currentFrame.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void HandleFailure(string base64, string label)
        {
            DialogResult dr = MessageBox.Show($"Hệ thống không tìm thấy thuốc '{label}' trong danh mục. Bạn có muốn chuyển sang tư vấn với AI Gemini không?",
                               "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                OnRequestChatAI?.Invoke(base64);
            }
        }

        private async Task<string?> CallRoboflowAPI(string base64Image)
        {
            string url = $"https://detect.roboflow.com/{MODEL_ENDPOINT}?api_key={API_KEY_ROBO}";
            using var client = new HttpClient();
            {
                var content = new StringContent(base64Image);
                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JObject.Parse(json);

                    // FIX: Kiểm tra null cho JSON token
                    if (result["predictions"] is JArray predictions && predictions.Count > 0)
                        return predictions[0]?["class"]?.ToString();
                }
            }
            return null;
        }

        private static string ImageToBase64(Image image)
        {
            using Bitmap bmp = new(image);
            using MemoryStream ms = new();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            return Convert.ToBase64String(ms.ToArray());
        }
        #endregion
    }
}