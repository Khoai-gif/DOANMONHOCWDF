#nullable disable

using DOANMONHOC.BLL;
using DOANMONHOC.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace DOANMONHOC
{
    public partial class frmHoaDon : Form
    {
        private string ConnectionString = @"Data Source=(local)\SQLEXPRESS;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True";

        public frmHoaDon()
        {
            InitializeComponent();

            TaiDanhSachThuoc();
            TaiLichSuHoaDon();
            TaiCanhBaoTonKho();
            NapGioHangMauDemo();
            CapNhatTongTien();
        }

        // ==================== TẢI DỮ LIỆU ====================
        private void TaiDanhSachThuoc()
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var dt = new DataTable();
                    new SqlDataAdapter("SELECT MaThuoc, TenThuoc FROM Thuoc ORDER BY TenThuoc", conn).Fill(dt);
                    cboTimThuoc.DisplayMember = "TenThuoc";
                    cboTimThuoc.ValueMember = "MaThuoc";
                    cboTimThuoc.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải thuốc: " + ex.Message); }
        }

        private void TaiLichSuHoaDon()
        {
            if (lstLichSu == null) return;
            try
            {
                lstLichSu.Items.Clear();
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT TOP 20 MaHD, NgayBan, TongTien, TrangThai
                                   FROM HoaDon ORDER BY MaHD DESC";
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            //kiem tra null va format tien
                            decimal tong = r["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TongTien"]);
                            lstLichSu.Items.Add(
                                $"HD#{r["MaHD"]}  |  {Convert.ToDateTime(r["NgayBan"]):dd/MM/yy HH:mm}  |  {tong:N0}đ  |  {r["TrangThai"]}"
                            );
                        }
                    }
                }
            }
            catch { }
        }

        private void TaiCanhBaoTonKho()
        {
            DataGridView dgv = this.Controls.Find("dgvCanhBao", true).FirstOrDefault() as DataGridView;
            if (dgv == null) return;
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT t.TenThuoc, k.MaLo, k.SoLuongTon, k.SoLuongCanhBao, k.NgayHetHan
                                   FROM Kho k JOIN Thuoc t ON k.MaThuoc = t.MaThuoc
                                   WHERE k.SoLuongTon <= k.SoLuongCanhBao
                                   ORDER BY k.SoLuongTon ASC";
                    var dt = new DataTable();
                    new SqlDataAdapter(sql, conn).Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch { }
        }

        private void NapGioHangMauDemo()
        {
            TaiThongTinThuocVaThemVaoGio("PAN01", 20);
            TaiThongTinThuocVaThemVaoGio("AMO01", 10);
            TaiThongTinThuocVaThemVaoGio("AUG01", 15);
            TaiThongTinThuocVaThemVaoGio("VITC01", 30);
            TaiThongTinThuocVaThemVaoGio("ASP01", 25);
            TaiThongTinThuocVaThemVaoGio("DEX01", 10);
        }

        private void TaiThongTinThuocVaThemVaoGio(string maThuoc, int soLuong)
        {
            if (dgvGioHang == null) return;
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT TOP 1 t.TenThuoc, t.GiaBan, k.NgayHetHan
                                   FROM Thuoc t
                                   LEFT JOIN Kho k ON k.MaThuoc = t.MaThuoc AND k.SoLuongTon > 0
                                   WHERE t.MaThuoc = @Ma
                                   ORDER BY k.NgayHetHan ASC";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", maThuoc);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                decimal gia = r["GiaBan"] == DBNull.Value ? 0 : Convert.ToDecimal(r["GiaBan"]);
                                string han = r["NgayHetHan"] == DBNull.Value ? "N/A" : Convert.ToDateTime(r["NgayHetHan"]).ToString("MM/yyyy");
                                decimal thanhTien = gia * soLuong;
                                dgvGioHang.Rows.Add(maThuoc, r["TenThuoc"].ToString(), soLuong, $"{gia:N0}", $"{thanhTien:N0}", han);
                            }
                        }
                    }
                }
            }
            catch { dgvGioHang.Rows.Add(maThuoc, maThuoc, soLuong, "0", "0", "N/A"); }
        }

        private void CboTimThuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTimThuoc.SelectedValue == null) return;
            string ma = cboTimThuoc.SelectedValue?.ToString() ?? "";
            if (string.IsNullOrEmpty(ma)) return;

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string sql = "SELECT TenThuoc, GiaBan FROM Thuoc WHERE MaThuoc=@ma";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", ma);
                        using (var r = cmd.ExecuteReader())
                            if (r.Read())
                                if (lblGiaBan != null)
                                    lblGiaBan.Text = $"Giá bán: {Convert.ToDecimal(r["GiaBan"]):N0} đ";
                    }

                    string sqlKho = "SELECT SUM(SoLuongTon) AS Ton, MIN(NgayHetHan) AS HanGanNhat FROM Kho WHERE MaThuoc=@ma AND SoLuongTon>0";
                    using (var cmd2 = new SqlCommand(sqlKho, conn))
                    {
                        cmd2.Parameters.AddWithValue("@ma", ma);
                        using (var r2 = cmd2.ExecuteReader())
                        {
                            if (r2.Read())
                            {
                                int ton = r2["Ton"] == DBNull.Value ? 0 : Convert.ToInt32(r2["Ton"]);
                                if (lblTonKho != null) lblTonKho.Text = $"Tồn kho: {ton:N0}";
                                if (lblHanDung != null)
                                    lblHanDung.Text = r2["HanGanNhat"] == DBNull.Value
                                        ? "Hạn: N/A"
                                        : $"Hạn gần: {Convert.ToDateTime(r2["HanGanNhat"]):MM/yyyy}";
                            }
                        }
                    }

                    TaiLoKhoChoThuoc(ma, conn);
                }
            }
            catch { }
        }
        private void TaiLoKhoChoThuoc(string maThuoc, SqlConnection conn)
        {
            if (dgvKho == null) return;
            dgvKho.Columns.Clear();
            string sql = @"SELECT k.MaLo, k.SoLuongTon, k.SoLuongCanhBao, k.GiaNhap,
                                  k.NgaySanXuat, k.NgayHetHan, k.ViTri
                           FROM Kho k WHERE k.MaThuoc=@ma AND k.SoLuongTon > 0
                           ORDER BY k.NgayHetHan ASC";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maThuoc);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvKho.DataSource = dt;
            }
        }
        private void BtnXuatPDF_Click_1(object sender, EventArgs e)
        {
            if (lstLichSu == null || lstLichSu.Items.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu lịch sử để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "PDF Document|*.pdf",
                FileName = "LichSuHoaDon_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string fontPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + "\\arial.ttf";
                BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                var fontTitle = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                var fontNormal = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.NORMAL);

                using (var stream = new FileStream(sfd.FileName, FileMode.Create))
                {
                    var pdfDoc = new Document(PageSize.A4, 30f, 30f, 40f, 40f);
                    PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();

                    var title = new Paragraph("LỊCH SỬ GIAO DỊCH NHÀ THUỐC", fontTitle) { Alignment = Element.ALIGN_CENTER };
                    pdfDoc.Add(title);
                    pdfDoc.Add(new iTextSharp.text.Chunk("\n\n"));

                    foreach (var item in lstLichSu.Items)
                    {
                        var p = new Paragraph("• " + item.ToString(), fontNormal) { SpacingAfter = 5f };
                        pdfDoc.Add(p);
                    }
                    pdfDoc.Close();
                }
                MessageBox.Show("Xuất file PDF thành công!\nĐã lưu tại: " + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvGioHang_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dgvGioHang.Columns["SoLuong"]?.Index || e.RowIndex < 0) return;
            var row = dgvGioHang.Rows[e.RowIndex];
            if (int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out int sl) &&
                decimal.TryParse(row.Cells["DonGia"].Value?.ToString()?.Replace(",", ""), out decimal gia))
            {
                row.Cells["ThanhTien"].Value = $"{sl * gia:N0}";
            }
            CapNhatTongTien();
        }

        private void dgvGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DgvGioHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGioHang.SelectedRows.Count == 0 || cboTimThuoc == null) return;
            string ma = dgvGioHang.SelectedRows[0].Cells["MaThuoc"].Value?.ToString();
            if (string.IsNullOrEmpty(ma)) return;
            foreach (DataRowView item in cboTimThuoc.Items)
                if (item["MaThuoc"].ToString() == ma) { cboTimThuoc.SelectedItem = item; break; }
        }

        private void BtnThemHang_Click(object sender, EventArgs e)
        {
            if (cboTimThuoc.SelectedValue == null) return;
            string ma = cboTimThuoc.SelectedValue.ToString();

            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.Cells["MaThuoc"].Value?.ToString() == ma)
                {
                    row.Cells["SoLuong"].Value = Convert.ToInt32(row.Cells["SoLuong"].Value) + sl;
                    CapNhatTongTien();
                    if (lblTongTien != null) lblTongTien.Text = $"✅ Đã cập nhật số lượng {ma}";
                    return;
                }
            }

            TaiThongTinThuocVaThemVaoGio(ma, sl);
            CapNhatTongTien();
            if (lblTongTien != null) lblTongTien.Text = $"✅ Đã thêm {ma} vào giỏ";
        }

        private void BtnXoaHang_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn dòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string ten = dgvGioHang.SelectedRows[0].Cells["TenThuoc"].Value?.ToString();
            if (MessageBox.Show($"Xóa [{ten}] khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvGioHang.Rows.Remove(dgvGioHang.SelectedRows[0]);
                CapNhatTongTien();
                if (lblTongTien != null) lblTongTien.Text = $"🗑 Đã xóa {ten}";
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvGioHang.Rows.Clear();
                CapNhatTongTien();
                if (lblTongTien != null) lblTongTien.Text = "🔄 Đã làm mới giỏ hàng";
            }
        }
        private void CapNhatTongTien()
        {
            decimal tong = 0;
            int soMon = 0;
            if (dgvGioHang != null)
            {
                foreach (DataGridViewRow row in dgvGioHang.Rows)
                {
                    if (row.IsNewRow) continue;
                    soMon++;
                    string tt = row.Cells["ThanhTien"].Value?.ToString()?.Replace(",", "") ?? "0";
                    if (decimal.TryParse(tt, out decimal val)) tong += val;
                }
            }
            if (lblTongTien != null) lblTongTien.Text = $"TỔNG TIỀN:   {tong:N0} đ";
            if (lblSoMon != null) lblSoMon.Text = $"{soMon} sản phẩm";
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnThanhToan.Enabled = false;
            btnThanhToan.Text = "⏳  Đang xử lý...";
            if (lblTongTien != null) lblTongTien.Text = "⏳ Đang thanh toán...";

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string sqlHD = @"INSERT INTO HoaDon (MaKH, MaNV, NgayBan, TrangThai)
                                     OUTPUT INSERTED.MaHD
                                     VALUES ('KH01','NV-001',GETDATE(),N'Đã thanh toán')";
                    int maHD = (int)new SqlCommand(sqlHD, conn, transaction).ExecuteScalar();

                    decimal tongTien = 0;
                    var dsCanDongGoi = new List<MonHangDTO>();

                    foreach (DataGridViewRow row in dgvGioHang.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string maThuoc = row.Cells["MaThuoc"].Value.ToString();
                        string tenThuoc = row.Cells["TenThuoc"].Value.ToString();
                        int soLuongCanMua = Convert.ToInt32(row.Cells["SoLuong"].Value);

                        float theTich = 50;
                        try
                        {
                            object obj = new SqlCommand($"SELECT ISNULL(TheTich,50) FROM Thuoc WHERE MaThuoc='{maThuoc}'", conn, transaction).ExecuteScalar();
                            if (obj != null) theTich = Convert.ToSingle(obj);
                        }
                        catch { }

                        for (int i = 0; i < soLuongCanMua; i++)
                            dsCanDongGoi.Add(new MonHangDTO { MaThuoc = maThuoc, TenThuoc = tenThuoc, TheTich = theTich });

                        // FEFO
                        var dsLo = new List<(string MaLo, int Ton, decimal GiaNhap)>();
                        string sqlKho = "SELECT MaLo, SoLuongTon, GiaNhap FROM Kho WHERE MaThuoc=@Ma AND SoLuongTon>0 ORDER BY NgayHetHan ASC";
                        using (var cmd = new SqlCommand(sqlKho, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Ma", maThuoc);
                            using (var r = cmd.ExecuteReader())
                                while (r.Read())
                                    dsLo.Add((r["MaLo"].ToString(), Convert.ToInt32(r["SoLuongTon"]), Convert.ToDecimal(r["GiaNhap"])));
                        }

                        foreach (var lo in dsLo)
                        {
                            if (soLuongCanMua <= 0) break;
                            int lay = Math.Min(lo.Ton, soLuongCanMua);
                            decimal giaBan = lo.GiaNhap * 1.2m;
                            soLuongCanMua -= lay;
                            tongTien += lay * giaBan;

                            new SqlCommand($"UPDATE Kho SET SoLuongTon=SoLuongTon-{lay} WHERE MaLo='{lo.MaLo}'", conn, transaction).ExecuteNonQuery();

                            using (var cmd = new SqlCommand("INSERT INTO ChiTietHoaDon (MaHD,MaThuoc,MaLo,SoLuong,DonGia) VALUES (@HD,@Ma,@Lo,@SL,@Gia)", conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@HD", maHD);
                                cmd.Parameters.AddWithValue("@Ma", maThuoc);
                                cmd.Parameters.AddWithValue("@Lo", lo.MaLo);
                                cmd.Parameters.AddWithValue("@SL", lay);
                                cmd.Parameters.AddWithValue("@Gia", giaBan);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (soLuongCanMua > 0)
                            throw new Exception($"Thuốc {maThuoc} không đủ số lượng trong kho!");
                    }

                    new SqlCommand($"UPDATE HoaDon SET TongTien={tongTien} WHERE MaHD={maHD}", conn, transaction).ExecuteNonQuery();
                    transaction.Commit();

                    dgvGioHang.Rows.Clear();
                    CapNhatTongTien();
                    TaiLichSuHoaDon();
                    if (lblTongTien != null) lblTongTien.Text = $"✅ Thanh toán thành công! Tổng: {tongTien:N0} đ";

                    XuLyDongGoi(tongTien, dsCanDongGoi);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (lblTongTien != null) lblTongTien.Text = "❌ Thanh toán thất bại!";
                }
            }

            btnThanhToan.Enabled = true;
            btnThanhToan.Text = "✅  THANH TOÁN";
        }
        private void XuLyDongGoi(decimal tongTien, List<MonHangDTO> gioHangDaChot)
        {
            try
            {
                var ketQua = new DongGoiBLL().ToiUuDongGoi(gioHangDaChot);
                var sb = new StringBuilder();
                sb.AppendLine($"✅ THANH TOÁN THÀNH CÔNG\n");
                sb.AppendLine($"💰 Tổng tiền hóa đơn: {tongTien:N0} đ\n");
                sb.AppendLine("1️⃣ THUẬT TOÁN XUẤT KHO (FEFO):");
                sb.AppendLine("   • Đã tự động quét và trừ số lượng các lô thuốc có Hạn Sử Dụng gần nhất.\n");
                sb.AppendLine($"2️⃣ THUẬT TOÁN ĐÓNG GÓI (FFD - First Fit Decreasing):");
                sb.AppendLine($"   • Đã sắp xếp và phân bổ vào {ketQua.Count} thùng tiêu chuẩn.");
                sb.AppendLine(new string('─', 50));

                if (ketQua.Count == 0)
                    sb.AppendLine("Không có sản phẩm nào để đóng gói.");
                else
                    foreach (var thung in ketQua)
                    {
                        sb.AppendLine($"\n📦 {thung.TenThung}");
                        var nhom = thung.DanhSachThuocBenTrong.GroupBy(x => x.TenThuoc).Select(g => new { g.Key, SL = g.Count() });
                        foreach (var item in nhom)
                            sb.AppendLine($"   🔹 {item.SL} x {item.Key}");
                    }

                Form f = new Form();
                f.Text = "Kết Quả Thanh Toán";
                f.Size = new Size(700, 500);
                f.StartPosition = FormStartPosition.CenterScreen;

                TextBox txt = new TextBox();
                txt.Multiline = true;
                txt.ScrollBars = ScrollBars.Vertical;
                txt.ReadOnly = true;
                txt.Dock = DockStyle.Fill;
                txt.Font = new System.Drawing.Font("Segoe UI", 10);
                txt.Text = sb.ToString();

                f.Controls.Add(txt);
                f.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi đóng gói: " + ex.Message); }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoLuong.Text, out int v)) v = 0;
            txtSoLuong.Text = (v + 1).ToString();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoLuong.Text, out int v)) v = 1;
            txtSoLuong.Text = (v > 1 ? v - 1 : 1).ToString();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
