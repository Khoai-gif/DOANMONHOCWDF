#nullable disable

using DOANMONHOC.Models;
using Microsoft.Data.SqlClient;
using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class frmTroLyAI : Form
    {
        private string ConnectionString = @"Data Source=(local)\SQLEXPRESS;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True";

        //vẽ đường line, màu điểm dữ liệu, màu text biểu đồ
        private Color clrPrimary = Color.FromArgb(41, 128, 185);
        private Color clrDanger = Color.FromArgb(231, 76, 60);
        private Color clrText = Color.FromArgb(44, 62, 80);

        private List<ThongTinBanHang> _duLieuHienTai = new List<ThongTinBanHang>();
        private float _duDoanThangMoi = 0;
        private List<float> _chartThucTe = new List<float>();
        private float _chartDuDoan = 0;
        private int _chartThangDuDoan = 0;

        public frmTroLyAI()
        {
            InitializeComponent();
        }

        private void frmTroLyAI_Load(object sender, EventArgs e)
        {
            NapDuLieu2025VaoSQL();
            lblHuongDanDuLieu.Visible = false;
            lblToaDoBieuDo.Visible = false;
            cboMaThuoc.SelectedIndexChanged += cboMaThuoc_SelectedIndexChanged;
            TaiDanhSachThuoc();
        }

        private void TaiDanhSachThuoc()
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var dt = new DataTable();
                    new SqlDataAdapter("SELECT MaThuoc, TenThuoc FROM Thuoc ORDER BY TenThuoc", conn).Fill(dt);

                    cboMaThuoc.DisplayMember = "TenThuoc"; cboMaThuoc.ValueMember = "MaThuoc"; cboMaThuoc.DataSource = dt.Copy();
                    cboLichSuThuoc.DisplayMember = "TenThuoc"; cboLichSuThuoc.ValueMember = "MaThuoc"; cboLichSuThuoc.DataSource = dt.Copy();
                    cboBieuDoThuoc.DisplayMember = "TenThuoc"; cboBieuDoThuoc.ValueMember = "MaThuoc"; cboBieuDoThuoc.DataSource = dt.Copy();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách thuốc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void cboMaThuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaThuoc.SelectedValue == null) return;
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT TenThuoc, DonViTinh, GiaBan FROM Thuoc WHERE MaThuoc=@ma", conn);
                    cmd.Parameters.AddWithValue("@ma", cboMaThuoc.SelectedValue.ToString());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            lblTenThuoc.Text = $"📦 {r["TenThuoc"]}  |  ĐVT: {r["DonViTinh"]}  |  Giá bán: {Convert.ToDecimal(r["GiaBan"]):N0} đ";
                    }
                }
            }
            catch { }
        }
        private async void NapDuLieu2025VaoSQL()
        {
            try
            {
                var api = new Services.WeatherApiService();
                var duLieu2025 = await api.LayToanBoThoiTiet2025Async();

                if (duLieu2025.Count == 0)
                {
                    MessageBox.Show("Không tải được dữ liệu từ API.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    // Lặp qua 365 ngày và Insert
                    foreach (var item in duLieu2025)
                    {
                        // Giả lập cúm tăng vào mùa lạnh (T12, T1, T2, T11) và tiêm chủng tháng 3, 9
                        int thang = item.Ngay.Month;
                        int cum = (thang == 12 || thang <= 2 || thang == 11) ? 80 : 40;
                        int tiemChung = (thang == 3 || thang == 9) ? 1 : 0;

                        string query = @"
                    IF NOT EXISTS (SELECT 1 FROM YeuToMoiTruong WHERE Ngay = @Ngay)
                    BEGIN
                        INSERT INTO YeuToMoiTruong (Ngay, NhietDo_TrungBinh, DoAm_TrungBinh, ChiSoCUM_Search, CoChienDichTiemChung) 
                        VALUES (@Ngay, @NhietDo, @DoAm, @Cum, @TiemChung)
                    END";

                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Ngay", item.Ngay.Date);
                            cmd.Parameters.AddWithValue("@NhietDo", item.NhietDo);
                            cmd.Parameters.AddWithValue("@DoAm", item.DoAm);
                            cmd.Parameters.AddWithValue("@Cum", cum);
                            cmd.Parameters.AddWithValue("@TiemChung", tiemChung);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                MessageBox.Show("Đã nạp thành công dữ liệu thời tiết 2025 vào CSDL!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDuDoan_Click(object sender, EventArgs e)
        {
            if (cboMaThuoc.SelectedValue == null) return;
            string maThuoc = cboMaThuoc.SelectedValue.ToString();

            btnDuDoan.Enabled = false;
            btnDuDoan.Text = "⏳  Đang kéo thời tiết API...";
            lblKetQua.Text = "🔄  Đang kết nối trạm thời tiết Hà Nội...";

            lblStatDuDoan.Text = "---";
            lblStatThangTruoc.Text = "---";
            lblStatTrungBinh.Text = "---";
            lblStatDinhCao.Text = "---";

            // GỌI API LẤY THỜI TIẾT HIỆN TẠI (2026)
            var weatherService = new Services.WeatherApiService();
            var (nhietDo, doAm) = await weatherService.LayThoiTietHienTaiAsync();

            // Hiển thị tọa độ Hà Nội lúc đang load
            lblKetQua.Text = $"📍 Khu vực: Hà Nội (Vĩ độ: 21.0285 - Kinh độ: 105.8542)\nNhiệt độ: {nhietDo}°C, Độ ẩm: {doAm}%. AI đang xử lý...";

            string msg = "", title = "";
            bool loi = false;

            await Task.Run(() =>
            {
                try
                {
                    // TRUYỀN THỜI TIẾT THỰC TẾ VÀO HÀM AI
                    (msg, title) = DuDoanDoanhSo_MLNET(maThuoc, nhietDo, doAm);
                }
                catch (Exception ex) { msg = "Lỗi: " + ex.Message; title = "Lỗi"; loi = true; }
            });

            btnDuDoan.Enabled = true;
            btnDuDoan.Text = "🔮  Dự Đoán Tháng Tới";

            if (loi)
            {
                MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblKetQua.Text = msg;

            // ĐÃ SỬA LỖI 1: Cập nhật đầy đủ 4 ô thống kê
            if (_duLieuHienTai.Count > 0)
            {
                float max = _duLieuHienTai.Max(x => x.SoLuongBan);
                float tb = _duLieuHienTai.Average(x => x.SoLuongBan);

                float thangMoi = DateTime.Now.Month + 1;
                if (thangMoi > 12) thangMoi = 1;
                float thangTruoc = thangMoi == 1 ? 12 : thangMoi - 1;

                var prev = _duLieuHienTai.FirstOrDefault(x => x.Thang == thangTruoc);
                float prevSl = prev?.SoLuongBan ?? tb;

                lblStatDuDoan.Text = $"{_duDoanThangMoi:N0}"; lblStatDuDoan.ForeColor = clrPrimary;
                lblStatThangTruoc.Text = $"{prevSl:N0}"; lblStatThangTruoc.ForeColor = clrText;
                lblStatTrungBinh.Text = $"{tb:N0}"; lblStatTrungBinh.ForeColor = clrText;
                lblStatDinhCao.Text = $"{max:N0}"; lblStatDinhCao.ForeColor = clrDanger;
            }
        }

        // Cập nhật tham số của hàm ML.NET
        private (string message, string title) DuDoanDoanhSo_MLNET(string maThuoc, float nhietDoThucTe, float doAmThucTe)
        {
            var tapDuLieu = new List<ThongTinBanHang>();

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_DuLieuAI", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tapDuLieu.Add(new ThongTinBanHang
                            {
                                Thang = Convert.ToSingle(reader["Thang"]),
                                NhietDo = Convert.ToSingle(reader["NhietDo"]),
                                DoAm = Convert.ToSingle(reader["DoAm"]),
                                ChiSoCum = Convert.ToSingle(reader["ChiSoCum"]),
                                TiemChung = Convert.ToSingle(reader["TiemChung"]),
                                SoLuongBan = Convert.ToSingle(reader["SoLuongBan"])
                            });
                        }
                    }
                }
            }

            _duLieuHienTai = tapDuLieu;

            if (tapDuLieu.Count < 6)
                return ($"Thuốc [{maThuoc}] chưa đủ dữ liệu lịch sử.\nHiện có: {tapDuLieu.Count} tháng, cần ít nhất 6 tháng.", "Thông báo");

            for (int i = 1; i < tapDuLieu.Count; i++)
                tapDuLieu[i].SoLuongThangTruoc = tapDuLieu[i - 1].SoLuongBan;
            tapDuLieu[0].SoLuongThangTruoc = tapDuLieu[0].SoLuongBan;

            var mlContext = new MLContext(seed: 0);
            var data = mlContext.Data.LoadFromEnumerable(tapDuLieu);
            var pipeline = mlContext.Transforms.Concatenate("Features",
                    nameof(ThongTinBanHang.Thang), nameof(ThongTinBanHang.NhietDo),
                    nameof(ThongTinBanHang.DoAm), nameof(ThongTinBanHang.ChiSoCum),
                    nameof(ThongTinBanHang.TiemChung), nameof(ThongTinBanHang.SoLuongThangTruoc))
                .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(mlContext.Regression.Trainers.FastTree(numberOfLeaves: 4, numberOfTrees: 50, minimumExampleCountPerLeaf: 2));

            var model = pipeline.Fit(data);

            float thangMoi = DateTime.Now.Month + 1;
            if (thangMoi > 12) thangMoi = 1;
            float thangTruoc = thangMoi == 1 ? 12 : thangMoi - 1;

            var dlThangTruoc = tapDuLieu.FirstOrDefault(x => x.Thang == thangTruoc);
            float prevSl = dlThangTruoc?.SoLuongBan ?? tapDuLieu.Average(x => x.SoLuongBan);

            // GÁN DỮ LIỆU TỪ API VÀO MÔ HÌNH DỰ ĐOÁN
            var input = new ThongTinBanHang
            {
                Thang = thangMoi,
                NhietDo = nhietDoThucTe,
                DoAm = doAmThucTe,
                ChiSoCum = tapDuLieu.Average(x => x.ChiSoCum),
                TiemChung = 0,
                SoLuongThangTruoc = prevSl
            };

            var engine = mlContext.Model.CreatePredictionEngine<ThongTinBanHang, KetQuaDuDoan>(model);
            float duDoan = Math.Max(1, (float)Math.Round(engine.Predict(input).SoLuongDuKien));
            _duDoanThangMoi = duDoan;

            string xuHuong = duDoan >= prevSl ? "📈 Tăng" : "📉 Giảm";
            float phanTram = prevSl > 0 ? Math.Abs((duDoan - prevSl) / prevSl * 100) : 0;
            float tb = tapDuLieu.Average(x => x.SoLuongBan);
            float max = tapDuLieu.Max(x => x.SoLuongBan);
            int thangMax = (int)tapDuLieu.First(x => x.SoLuongBan == max).Thang;

            return (
                $"📊 KẾT QUẢ DỰ ĐOÁN THÁNG {(int)thangMoi}\n" +
                $"{'─'.ToString().PadRight(50, '─')}\n\n" +
                $"  🎯  Dự kiến bán được:     {duDoan:N0} sản phẩm\n" +
                $"  📅  Tháng trước bán:       {prevSl:N0} sản phẩm\n" +
                $"  {xuHuong}  Biến động:             {phanTram:F1}%\n\n" +
                $"{'─'.ToString().PadRight(50, '─')}\n\n" +
                $"  📍  Trạm khí tượng:        Hà Nội (Vĩ độ: 21.0285 - Kinh độ: 105.8542)\n" +
                $"  🌤️  Môi trường:            {nhietDoThucTe:F1}°C | Độ ẩm: {doAmThucTe:F1}%\n" +
                $"  📊  Trung bình 12 tháng:   {tb:N0} sản/tháng\n" +
                $"  🏆  Tháng bán cao nhất:    Tháng {thangMax} ({max:N0} sản phẩm)\n" +
                $"  🤖  Thuật toán:            FastTree Regression (ML.NET)\n" +
                $"  📁  Dữ liệu huấn luyện:    {tapDuLieu.Count} tháng lịch sử",
                "Trợ lý AI phân tích"
            );
        }

        private void btnTaiLichSu_Click(object sender, EventArgs e)
        {
            if (cboLichSuThuoc.SelectedValue == null) return;
            TaiLichSuBanHang(cboLichSuThuoc.SelectedValue.ToString());
        }

        private void TaiLichSuBanHang(string maThuoc)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_DuLieuAI", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    dgvLichSu.Columns.Clear();
                    dgvLichSu.DataSource = null;

                    var dtHien = new DataTable();
                    dtHien.Columns.Add("Tháng", typeof(string));
                    dtHien.Columns.Add("Số Lượng Bán", typeof(int));
                    dtHien.Columns.Add("Nhiệt Độ TB (°C)", typeof(string));
                    dtHien.Columns.Add("Độ Ẩm TB (%)", typeof(string));
                    dtHien.Columns.Add("Chỉ Số Cúm", typeof(string));
                    dtHien.Columns.Add("Tiêm Chủng", typeof(string));
                    dtHien.Columns.Add("Đánh Giá", typeof(string));

                    string[] tenThang = { "", "Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4",
                        "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8",
                        "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12" };

                    int tongBan = 0, dinhCao = 0, thangDinh = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        int t = Convert.ToInt32(row["Thang"]);
                        int sl = Convert.ToInt32(row["SoLuongBan"]);
                        tongBan += sl;
                        if (sl > dinhCao) { dinhCao = sl; thangDinh = t; }

                        string danhGia = sl > 300 ? "🔥 Rất cao" : sl > 200 ? "📈 Cao" : sl > 100 ? "✅ Bình thường" : "📉 Thấp";

                        dtHien.Rows.Add(
                            tenThang[t],
                            sl,
                            $"{Convert.ToDouble(row["NhietDo"]):F1}°C",
                            $"{Convert.ToDouble(row["DoAm"]):F1}%",
                            $"{Convert.ToDouble(row["ChiSoCum"]):F0}/100",
                            Convert.ToInt32(row["TiemChung"]) == 1 ? "✅ Có" : "❌ Không",
                            danhGia
                        );
                    }

                    dgvLichSu.DataSource = dtHien;

                    lblTongBan.Text = $"Tổng: {tongBan:N0}";
                    lblTrungBinh.Text = $"TB: {(dt.Rows.Count > 0 ? tongBan / dt.Rows.Count : 0):N0}/tháng";
                    lblDinhCao.Text = $"Đỉnh: T{thangDinh} ({dinhCao:N0})";
                    lblHuongDanDuLieu.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnVeBieuDo_Click(object sender, EventArgs e)
        {
            if (cboBieuDoThuoc.SelectedValue == null) return;
            string ma = cboBieuDoThuoc.SelectedValue.ToString();
            string ten = ((DataRowView)cboBieuDoThuoc.SelectedItem)?["TenThuoc"]?.ToString() ?? ma;

            lblToaDoBieuDo.Text = "📍 Biểu đồ phân tích khu vực Hà Nội (Vĩ độ: 21.0285 - Kinh độ: 105.8542)";
            lblToaDoBieuDo.Visible = true;
            // Lấy thời tiết thực tế từ API để vẽ điểm dự đoán trên biểu đồ cho chính xác
            var weatherService = new Services.WeatherApiService();
            var (nhietDo, doAm) = await weatherService.LayThoiTietHienTaiAsync();

            // Truyền thêm nhiệt độ và độ ẩm vào hàm tải biểu đồ
            TaiBieuDo(ma, ten, nhietDo, doAm);
        }

        private void TaiBieuDo(string maThuoc, string tenThuoc, float nhietDoThucTe, float doAmThucTe)
        {
            try
            {
                // Reset dữ liệu biểu đồ
                _chartThucTe.Clear();
                _chartDuDoan = 0;

                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("sp_DuLieuAI", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);

                    var list = new List<ThongTinBanHang>();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ThongTinBanHang
                            {
                                Thang = Convert.ToSingle(r["Thang"]),
                                NhietDo = Convert.ToSingle(r["NhietDo"]),
                                DoAm = Convert.ToSingle(r["DoAm"]),
                                ChiSoCum = Convert.ToSingle(r["ChiSoCum"]),
                                TiemChung = Convert.ToSingle(r["TiemChung"]),
                                SoLuongBan = Convert.ToSingle(r["SoLuongBan"])
                            });
                            _chartThucTe.Add(Convert.ToSingle(r["SoLuongBan"]));
                        }
                    }

                    if (list.Count >= 6)
                    {
                        for (int i = 1; i < list.Count; i++)
                            list[i].SoLuongThangTruoc = list[i - 1].SoLuongBan;
                        list[0].SoLuongThangTruoc = list[0].SoLuongBan;

                        var mlContext = new MLContext(seed: 0);
                        var data = mlContext.Data.LoadFromEnumerable(list);
                        var pipeline = mlContext.Transforms.Concatenate("Features",
                                nameof(ThongTinBanHang.Thang), nameof(ThongTinBanHang.NhietDo),
                                nameof(ThongTinBanHang.DoAm), nameof(ThongTinBanHang.ChiSoCum),
                                nameof(ThongTinBanHang.TiemChung), nameof(ThongTinBanHang.SoLuongThangTruoc))
                            .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                            .Append(mlContext.Regression.Trainers.FastTree(numberOfLeaves: 4, numberOfTrees: 50, minimumExampleCountPerLeaf: 2));

                        var model = pipeline.Fit(data);
                        float thangMoi = DateTime.Now.Month + 1;
                        if (thangMoi > 12) thangMoi = 1;
                        _chartThangDuDoan = (int)thangMoi;

                        float thangTruoc = thangMoi == 1 ? 12 : thangMoi - 1;
                        var prev = list.FirstOrDefault(x => x.Thang == thangTruoc);
                        float prevSl = prev?.SoLuongBan ?? list.Average(x => x.SoLuongBan);

                        // THAY ĐỔI QUAN TRỌNG: Nạp API vào ModelInput
                        var input = new ThongTinBanHang
                        {
                            Thang = thangMoi,
                            NhietDo = nhietDoThucTe, // Đã lấy từ API
                            DoAm = doAmThucTe,       // Đã lấy từ API
                            ChiSoCum = list.Average(x => x.ChiSoCum),
                            TiemChung = 0,
                            SoLuongThangTruoc = prevSl
                        };

                        var engine = mlContext.Model.CreatePredictionEngine<ThongTinBanHang, KetQuaDuDoan>(model);
                        _chartDuDoan = Math.Max(1, (float)Math.Round(engine.Predict(input).SoLuongDuKien));
                    }
                }

                lblChartTitle.Text = $"📊 Biểu đồ: {tenThuoc}  |  Dự đoán T{_chartThangDuDoan}: {_chartDuDoan:N0} sản phẩm";
                lblChartTitle.ForeColor = clrPrimary;
                pnlChart.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi vẽ biểu đồ: " + ex.Message);
            }
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = pnlChart.Width, h = pnlChart.Height;
            int padL = 70, padR = 40, padT = 40, padB = 60;
            int chartW = w - padL - padR;
            int chartH = h - padT - padB;

            g.Clear(Color.White);

            if (_chartThucTe.Count == 0)
            {
                g.DrawString("Chọn thuốc và nhấn 'Vẽ Biểu Đồ' để xem biểu đồ",
                    new System.Drawing.Font("Segoe UI", 11f), Brushes.Gray,
                    new RectangleF(0, 0, w, h),
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                return;
            }

            // Grid
            float maxVal = Math.Max(_chartThucTe.Max(), _chartDuDoan) * 1.2f;
            int gridLines = 5;
            using (var penGrid = new Pen(Color.FromArgb(220, 220, 220), 1f) { DashStyle = DashStyle.Dash })
            {
                for (int i = 0; i <= gridLines; i++)
                {
                    float y = padT + chartH - (chartH * i / gridLines);
                    g.DrawLine(penGrid, padL, y, padL + chartW, y);
                    float val = maxVal * i / gridLines;
                    g.DrawString($"{val:N0}", new System.Drawing.Font("Segoe UI", 8f), Brushes.Gray,
                        new RectangleF(0, y - 8, padL - 5, 16),
                        new StringFormat { Alignment = StringAlignment.Far });
                }
            }

            // Axes
            using (var penAxis = new Pen(Color.FromArgb(180, 180, 180), 1.5f))
            {
                g.DrawLine(penAxis, padL, padT, padL, padT + chartH);
                g.DrawLine(penAxis, padL, padT + chartH, padL + chartW, padT + chartH);
            }

            // Tháng labels
            string[] thangLabels = { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };
            int n = _chartThucTe.Count;
            float stepX = chartW / (float)(n + 1);

            for (int i = 0; i < n; i++)
            {
                float x = padL + stepX * (i + 1);
                g.DrawString(i < thangLabels.Length ? thangLabels[i] : $"T{i + 1}",
                    new System.Drawing.Font("Segoe UI", 8.5f), Brushes.Gray,
                    new RectangleF(x - 15, padT + chartH + 6, 30, 20),
                    new StringFormat { Alignment = StringAlignment.Center });
            }

            // Vùng fill
            var fillPoints = new List<PointF>();
            fillPoints.Add(new PointF(padL + stepX, padT + chartH));
            for (int i = 0; i < n; i++)
            {
                float x = padL + stepX * (i + 1);
                float y = padT + chartH - (chartH * _chartThucTe[i] / maxVal);
                fillPoints.Add(new PointF(x, y));
            }
            fillPoints.Add(new PointF(padL + stepX * n, padT + chartH));

            using (var fillBrush = new LinearGradientBrush(
                new PointF(0, padT), new PointF(0, padT + chartH),
                Color.FromArgb(60, 41, 128, 185), Color.FromArgb(5, 41, 128, 185)))
            {
                if (fillPoints.Count > 2)
                    g.FillPolygon(fillBrush, fillPoints.ToArray());
            }

            // Line thực tế
            var pts = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                pts[i].X = padL + stepX * (i + 1);
                pts[i].Y = padT + chartH - (chartH * _chartThucTe[i] / maxVal);
            }

            using (var penLine = new Pen(clrPrimary, 2.5f))
            {
                if (n > 1) g.DrawLines(penLine, pts);
            }

            // Điểm dữ liệu
            for (int i = 0; i < n; i++)
            {
                g.FillEllipse(Brushes.White, pts[i].X - 5, pts[i].Y - 5, 10, 10);
                using (var penDot = new Pen(clrPrimary, 2f))
                    g.DrawEllipse(penDot, pts[i].X - 5, pts[i].Y - 5, 10, 10);

                // Value label
                g.DrawString(_chartThucTe[i].ToString("N0"),
                    new System.Drawing.Font("Segoe UI", 7.5f, FontStyle.Bold),
                    new SolidBrush(clrPrimary),
                    new RectangleF(pts[i].X - 20, pts[i].Y - 20, 40, 14),
                    new StringFormat { Alignment = StringAlignment.Center });
            }

            // Điểm dự đoán
            if (_chartDuDoan > 0 && _chartThangDuDoan > 0)
            {
                float xPred = padL + stepX * (_chartThangDuDoan);
                float yPred = padT + chartH - (chartH * _chartDuDoan / maxVal);

                // Đường nét đứt đến điểm dự đoán
                if (n > 0)
                {
                    using (var penDash = new Pen(clrDanger, 2f) { DashStyle = DashStyle.Dash })
                        g.DrawLine(penDash, pts[n - 1].X, pts[n - 1].Y, xPred, yPred);
                }

                // Điểm dự đoán (hình thoi)
                var diamond = new PointF[]
                {
                    new PointF(xPred, yPred - 9),
                    new PointF(xPred + 9, yPred),
                    new PointF(xPred, yPred + 9),
                    new PointF(xPred - 9, yPred)
                };
                g.FillPolygon(new SolidBrush(clrDanger), diamond);

                g.DrawString($"T{_chartThangDuDoan}\n{_chartDuDoan:N0}",
                    new System.Drawing.Font("Segoe UI", 8f, FontStyle.Bold),
                    new SolidBrush(clrDanger),
                    new RectangleF(xPred - 25, yPred - 38, 50, 28),
                    new StringFormat { Alignment = StringAlignment.Center });
            }

            // Legend
            g.FillEllipse(new SolidBrush(clrPrimary), w - 200, padT, 12, 12);
            g.DrawString("Thực tế", new System.Drawing.Font("Segoe UI", 9f), new SolidBrush(clrText), w - 183, padT - 1);
            g.FillPolygon(new SolidBrush(clrDanger), new PointF[]
            {
                new PointF(w - 197, padT + 22), new PointF(w - 188, padT + 16),
                new PointF(w - 179, padT + 22), new PointF(w - 188, padT + 28)
            });
            g.DrawString("Dự đoán", new System.Drawing.Font("Segoe UI", 9f), new SolidBrush(clrText), w - 183, padT + 14);
        }

        private void lblStatTrungBinh_Click(object sender, EventArgs e)
        {
        }

        private void lblStatThangTruoc_Click(object sender, EventArgs e)
        {
        }

        private void dgvLichSu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblStatDuDoan_Click(object sender, EventArgs e)
        {

        }
    }
}