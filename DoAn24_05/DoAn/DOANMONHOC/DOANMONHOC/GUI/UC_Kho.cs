#nullable disable

using DOANMONHOC.BLL;
using DOANMONHOC.DAL;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics; // Thêm thư viện này để mở file sau khi xuất
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOANMONHOC.GUI
{
    public partial class UC_Kho : UserControl
    {
        public UC_Kho()
        {
            InitializeComponent();
            this.Load += async (s, e) => await InitializeDataAsync();
        }

        private async Task InitializeDataAsync()
        {
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                DataTable dt = await Task.Run(() => KhoBLL.GetList());

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvKho.DataSource = dt;
                    dgvKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                else
                {
                    Console.WriteLine("Kho trống.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hệ thống gặp sự cố: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UC_Kho_Load(object sender, EventArgs e)
        {
            EnsureLichSuXuatKhoTable();
            LoadThuoc();
            LoadNCC();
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
            catch { }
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
        void EnsureLichSuXuatKhoTable()
        {
            try
            {
                string sql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LichSuXuatKho' AND xtype='U')BEGIN
                        CREATE TABLE LichSuXuatKho (
                            MaLS        INT IDENTITY(1,1) PRIMARY KEY,
                            MaThuoc     NVARCHAR(50)    NOT NULL,
                            MaLo        NVARCHAR(50)    NOT NULL,
                            SoLuongXuat INT             NOT NULL,
                            NgayXuat    DATETIME        DEFAULT GETDATE(),
                            LyDo        NVARCHAR(255)
                        )
                    END";
                DataProvider.Instance.ExecuteNonQuery(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Không thể tạo bảng LichSuXuatKho: " + ex.Message);
            }
        }

        void LoadData()
        {
            try
            {
                string sql = @"SELECT k.MaLo, k.MaThuoc, k.MaNCC, t.TenThuoc, k.SoLuongTon, 
                        k.NgaySanXuat, k.NgayHetHan, k.GiaNhap, n.TenNCC
               FROM Kho k
               JOIN Thuoc t ON k.MaThuoc = t.MaThuoc
               LEFT JOIN NhaCungCap n ON k.MaNCC = n.MaNCC";

                dgvKho.AutoGenerateColumns = true;
                dgvKho.DataSource = DataProvider.Instance.ExecuteQuery(sql);

                if (dgvKho.Columns.Count > 0)
                {
                    dgvKho.Columns["MaLo"].HeaderText = "Mã lô";
                    dgvKho.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                    dgvKho.Columns["SoLuongTon"].HeaderText = "Số lượng";
                    dgvKho.Columns["NgaySanXuat"].HeaderText = "NSX";
                    dgvKho.Columns["NgayHetHan"].HeaderText = "HSD";
                    dgvKho.Columns["GiaNhap"].HeaderText = "Giá nhập";
                    dgvKho.Columns["TenNCC"].HeaderText = "Nhà cung cấp";

                    dgvKho.Columns["MaThuoc"].Visible = false;
                    dgvKho.Columns["MaNCC"].Visible = false;

                    dgvKho.Columns["NgaySanXuat"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvKho.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvKho.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmChiTietKho frm = new frmChiTietKho();
            frm.isAddMode = true; // Báo cho form phụ biết là đang THÊM

            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn dòng nào trên lưới chưa
            if (dgvKho.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn lô thuốc cần sửa từ danh sách bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Khởi tạo form phụ
            frmChiTietKho frm = new frmChiTietKho();
            frm.isAddMode = false; // Báo cờ hiệu là đang SỬA (không phải thêm)

            // Lấy mã lô của dòng đang chọn trên lưới truyền sang form phụ
            frm.maLoCanSua = dgvKho.CurrentRow.Cells["MaLo"].Value.ToString();

            // 3. Hiển thị form phụ lên và chờ kết quả
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData(); // Nếu sửa thành công và đóng form, tự động F5 lại bảng dữ liệu chính
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKho.CurrentRow == null || dgvKho.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn lô hàng cần xóa từ danh sách bên dưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Lấy mã lô trực tiếp từ dòng đang được bôi xanh trên DataGridView
            string maLo = dgvKho.CurrentRow.Cells["MaLo"].Value.ToString();

            DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa vĩnh viễn lô hàng [{maLo}] không?\nHành động này không thể hoàn tác!",
                                              "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    string sql = $"DELETE FROM Kho WHERE MaLo = '{maLo}'";

                    if (DataProvider.Instance.ExecuteNonQuery(sql) > 0)
                    {
                        MessageBox.Show("Đã xóa lô hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); // F5 lại lưới ngay lập tức
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy lô hàng để xóa. Vui lòng làm mới danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == 547)
                    {
                        MessageBox.Show("TỪ CHỐI XÓA: Lô thuốc này đã phát sinh giao dịch (đã xuất bán trong Hóa Đơn).\nViệc xóa sẽ làm sai lệch sổ sách kế toán. Nếu muốn, bạn chỉ có thể xuất hết số lượng về 0!", "Bảo vệ Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi Cơ sở dữ liệu: " + sqlEx.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống khi xóa: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        void FormatGrid()
        {
            if (dgvKho.Columns.Count > 0)
            {
                if (dgvKho.Columns.Contains("MaLo")) dgvKho.Columns["MaLo"].HeaderText = "Mã lô";
                if (dgvKho.Columns.Contains("TenThuoc")) dgvKho.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                if (dgvKho.Columns.Contains("SoLuongTon")) dgvKho.Columns["SoLuongTon"].HeaderText = "Số lượng";
                if (dgvKho.Columns.Contains("NgaySanXuat")) dgvKho.Columns["NgaySanXuat"].HeaderText = "NSX";
                if (dgvKho.Columns.Contains("NgayHetHan")) dgvKho.Columns["NgayHetHan"].HeaderText = "HSD";
                if (dgvKho.Columns.Contains("GiaNhap")) dgvKho.Columns["GiaNhap"].HeaderText = "Giá nhập";
                if (dgvKho.Columns.Contains("TenNCC")) dgvKho.Columns["TenNCC"].HeaderText = "Nhà cung cấp";

                if (dgvKho.Columns.Contains("MaThuoc")) dgvKho.Columns["MaThuoc"].Visible = false;
                if (dgvKho.Columns.Contains("MaNCC")) dgvKho.Columns["MaNCC"].Visible = false;

                if (dgvKho.Columns.Contains("NgaySanXuat")) dgvKho.Columns["NgaySanXuat"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dgvKho.Columns.Contains("NgayHetHan")) dgvKho.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dgvKho.Columns.Contains("GiaNhap")) dgvKho.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            }
        }
        private void btnKiemKho_Click(object sender, EventArgs e)
        {
            try
            {
                // ==================== TỔNG HỢP KHO ====================

                string sqlTongHop = @"
        SELECT 
            COUNT(DISTINCT MaLo) AS SoLo,
            COUNT(DISTINCT MaThuoc) AS SoLoaiThuoc,
            SUM(SoLuongTon) AS TongSoLuong,
            SUM(SoLuongTon * GiaNhap) AS TongGiaTri,

            SUM(CASE 
                    WHEN NgayHetHan < GETDATE() 
                    THEN 1 ELSE 0 
                END) AS LoHetHan,

            SUM(CASE 
                    WHEN NgayHetHan BETWEEN GETDATE() 
                    AND DATEADD(DAY,30,GETDATE()) 
                    THEN 1 ELSE 0 
                END) AS LoSapHetHan,

            SUM(CASE 
                    WHEN SoLuongTon <= 10 
                    THEN 1 ELSE 0 
                END) AS LoCanKho
        FROM Kho";

                DataTable dt = DataProvider.Instance.ExecuteQuery(sqlTongHop);

                DataRow r = dt.Rows[0];

                int soLo = r["SoLo"] != DBNull.Value
                    ? Convert.ToInt32(r["SoLo"]) : 0;

                int soLoai = r["SoLoaiThuoc"] != DBNull.Value
                    ? Convert.ToInt32(r["SoLoaiThuoc"]) : 0; int tongSL = r["TongSoLuong"] != DBNull.Value
                    ? Convert.ToInt32(r["TongSoLuong"]) : 0;

                decimal tongGT = r["TongGiaTri"] != DBNull.Value
                    ? Convert.ToDecimal(r["TongGiaTri"]) : 0;

                int loHetHan = r["LoHetHan"] != DBNull.Value
                    ? Convert.ToInt32(r["LoHetHan"]) : 0;

                int loSapHetHan = r["LoSapHetHan"] != DBNull.Value
                    ? Convert.ToInt32(r["LoSapHetHan"]) : 0;

                int loCanKho = r["LoCanKho"] != DBNull.Value
                    ? Convert.ToInt32(r["LoCanKho"]) : 0;


                // ==================== LẤY DANH SÁCH LÔ CÓ VẤN ĐỀ ====================

                string filterSql = @"
        SELECT 
            k.MaLo,
            k.MaThuoc,
            k.MaNCC,
            t.TenThuoc,
            k.SoLuongTon,
            k.NgaySanXuat,
            k.NgayHetHan,
            k.GiaNhap,
            n.TenNCC,

            CASE
                WHEN k.NgayHetHan < GETDATE()
                    THEN N'Đã hết hạn'

                WHEN k.NgayHetHan < DATEADD(DAY,30,GETDATE())
                    THEN N'Sắp hết hạn'

                WHEN k.SoLuongTon <= 10
                    THEN N'Cạn kho'
            END AS TrangThai

        FROM Kho k

        JOIN Thuoc t
            ON k.MaThuoc = t.MaThuoc

        LEFT JOIN NhaCungCap n
            ON k.MaNCC = n.MaNCC

        WHERE
            k.NgayHetHan < DATEADD(DAY,30,GETDATE())
            OR k.SoLuongTon <= 10

        ORDER BY k.NgayHetHan ASC";


                DataTable dtVanDe =
                    DataProvider.Instance.ExecuteQuery(filterSql);


                // ==================== THÔNG BÁO ====================

                string msg =
                    "===== BÁO CÁO KIỂM KHO =====\n\n" +

                    $"📦 Tổng số lô           : {soLo}\n" +
                    $"💊 Số loại thuốc        : {soLoai}\n" +
                    $"📚 Tổng số lượng tồn    : {tongSL:N0}\n" +
                    $"💰 Tổng giá trị tồn     : {tongGT:N0} VNĐ\n\n" +

                    "===== CẢNH BÁO =====\n\n" +

                    $"⛔ Lô đã hết hạn        : {loHetHan}\n" +
                    $"⚠ Lô sắp hết hạn       : {loSapHetHan}\n" +
                    $"📉 Lô cạn kho (≤10)    : {loCanKho}\n\n" +

                    $"⚠ Hiện có {dtVanDe.Rows.Count} lô cần kiểm tra.\n\n" +

                    "Nhấn YES để xem chi tiết trên bảng dữ liệu.";


                DialogResult dr = MessageBox.Show(
                    msg,
                    "Kiểm Kho",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );


                // ==================== HIỂN THỊ GRID ====================

                if (dr == DialogResult.Yes)
                {
                    dgvKho.DataSource = dtVanDe; FormatGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kiểm kho: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra ComboBox Thuốc
                if (cboThuoc.SelectedValue == null || string.IsNullOrEmpty(cboThuoc.SelectedValue.ToString()))
                {
                    MessageBox.Show("Vui lòng chọn thuốc cần xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string maThuoc = cboThuoc.SelectedValue.ToString().Trim();

                // 2. Kiểm tra Số lượng xuất
                int soLuongXuat;
                if (!int.TryParse(txtSoLuong.Text, out soLuongXuat) || soLuongXuat <= 0)
                {
                    MessageBox.Show("Số lượng xuất phải là số nguyên dương!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Lấy tên nhân viên (Thêm N trước chuỗi để không lỗi Tiếng Việt)
                string tenNhanVien = "NV_Admin";

                // 4. Tìm các lô thuốc còn hàng theo quy tắc FEFO (Hạn gần nhất xuất trước)
                string sqlGetBatches = $"SELECT MaLo, SoLuongTon FROM Kho WHERE MaThuoc = '{maThuoc}' AND SoLuongTon > 0 ORDER BY NgayHetHan ASC";
                DataTable dt = DataProvider.Instance.ExecuteQuery(sqlGetBatches);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy lô hàng nào còn hạn hoặc còn tồn kho cho thuốc này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 5. Kiểm tra xem tổng kho có đủ hàng để xuất không
                int tổngTồnHiệnTại = 0;
                foreach (DataRow r in dt.Rows)
                {
                    tổngTồnHiệnTại += Convert.ToInt32(r["SoLuongTon"]);
                }

                if (tổngTồnHiệnTại < soLuongXuat)
                {
                    MessageBox.Show($"Số lượng tồn kho không đủ! Trong kho chỉ còn tổng cộng: {tổngTồnHiệnTại}", "Cảnh báo cạn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 6. Xây dựng chuỗi Transaction SQL an toàn
                StringBuilder sqlBatch = new StringBuilder();
                sqlBatch.AppendLine("BEGIN TRANSACTION;");

                int canXuat = soLuongXuat;

                foreach (DataRow row in dt.Rows)
                {
                    if (canXuat <= 0) break;

                    string maLo = row["MaLo"].ToString().Trim();
                    int tonHienTai = Convert.ToInt32(row["SoLuongTon"]);
                    int thucXuat = (tonHienTai >= canXuat) ? canXuat : tonHienTai;

                    // Câu lệnh UPDATE trừ kho
                    sqlBatch.AppendLine($"UPDATE Kho SET SoLuongTon = SoLuongTon - {thucXuat} WHERE MaLo = '{maLo}';");

                    // Câu lệnh INSERT vào bảng lịch sử (Chú ý chữ N trước chuỗi lý do để tránh lỗi tiếng Việt)
                    sqlBatch.AppendLine($@"INSERT INTO LichSuXuatKho (MaThuoc, MaLo, SoLuongXuat, NgayXuat, LyDo) 
                                   VALUES ('{maThuoc}', '{maLo}', {thucXuat}, GETDATE(), N'Xuất kho bởi: {tenNhanVien}');");

                    canXuat -= thucXuat;
                }

                sqlBatch.AppendLine("COMMIT TRANSACTION;");

                // 7. Thực thi truy vấn
                int kếtQuả = DataProvider.Instance.ExecuteNonQuery(sqlBatch.ToString());

                if (kếtQuả > 0)
                {
                    MessageBox.Show($"Xuất kho thành công {soLuongXuat} đơn vị thuốc!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSoLuong.Clear();
                    LoadData(); // F5 lại lưới hiển thị kho
                }
                else
                {
                    MessageBox.Show("Lệnh thực hiện thành công nhưng không có dòng nào bị thay đổi trong CSDL. Hãy kiểm tra lại Mã Thuốc / Mã Lô!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Hiển thị chi tiết lỗi từ SQL Server để dễ debug
                MessageBox.Show("Lỗi xuất kho dữ liệu: " + ex.Message, "Lỗi Hệ Thống SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            try
            {
                Form frmHistory = new Form();
                frmHistory.Text = "SỔ NHẬT KÝ XUẤT KHO / HỦY HÀNG";
                frmHistory.Size = new Size(800, 450);
                frmHistory.StartPosition = FormStartPosition.CenterScreen;
                frmHistory.Icon = SystemIcons.Information;

                DataGridView dgvHistory = new DataGridView();
                dgvHistory.Dock = DockStyle.Fill;
                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHistory.ReadOnly = true;
                dgvHistory.AllowUserToAddRows = false;
                dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                string sql = @"SELECT 
                    ls.MaLS         AS [Mã Phiếu], 
                    t.TenThuoc      AS [Tên Thuốc], 
                    ls.MaLo         AS [Mã Lô], 
                    ls.SoLuongXuat  AS [Số Lượng Trừ], 
                    ls.NgayXuat     AS [Ngày Thực Hiện], 
                    ls.LyDo         AS [Lý Do Xuất]
                FROM LichSuXuatKho ls
                JOIN Thuoc t ON ls.MaThuoc = t.MaThuoc
                ORDER BY ls.NgayXuat DESC";

                // FIX: Gán kết quả query vào DataSource (trước đây bị bỏ qua kết quả)
                DataTable dtHistory = DataProvider.Instance.ExecuteQuery(sql);
                dgvHistory.DataSource = dtHistory;

                frmHistory.Controls.Add(dgvHistory);
                frmHistory.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải lịch sử xuất kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvKho.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu kho để xuất báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OfficeOpenXml.ExcelPackage package = new OfficeOpenXml.ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("BaoCaoTonKho"); worksheet.Cells["A1"].Value = "BÁO CÁO CHI TIẾT TỒN KHO NHÀ THUỐC";
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A2"].Value = "Ngày lập báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    int excelCol = 1;
                    List<int> visibleColumns = new List<int>();

                    for (int i = 0; i < dgvKho.Columns.Count; i++)
                    {
                        if (dgvKho.Columns[i].Visible)
                        {
                            worksheet.Cells[4, excelCol].Value = dgvKho.Columns[i].HeaderText;
                            worksheet.Cells[4, excelCol].Style.Font.Bold = true;
                            worksheet.Cells[4, excelCol].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            visibleColumns.Add(i);
                            excelCol++;
                        }
                    }

                    for (int row = 0; row < dgvKho.Rows.Count; row++)
                    {
                        for (int col = 0; col < visibleColumns.Count; col++)
                        {
                            int dgvColIndex = visibleColumns[col];
                            var cellValue = dgvKho.Rows[row].Cells[dgvColIndex].Value;

                            if (cellValue is DateTime)
                                worksheet.Cells[row + 5, col + 1].Value = ((DateTime)cellValue).ToString("dd/MM/yyyy");
                            else
                                worksheet.Cells[row + 5, col + 1].Value = cellValue?.ToString();

                            worksheet.Cells[row + 5, col + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }
                    }

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "Excel Files|*.xlsx";
                    sfd.FileName = "BaoCaoTonKho_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        System.IO.File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());

                        DialogResult openDr = MessageBox.Show(
                            "Xuất báo cáo thành công! Bạn có muốn mở file ngay không?", "Hoàn tất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (openDr == DialogResult.Yes)
                        {
                            // FIX: Dùng ProcessStartInfo với UseShellExecute = true
                            // thay vì Process.Start(filename) không hoạt động trên .NET 5+
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = sfd.FileName,
                                UseShellExecute = true  // <-- Dòng quan trọng
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Bắt buộc có xác nhận để tránh bấm nhầm (Ăn điểm UX)
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đóng cửa sổ Quản lý Kho không?",
                                               "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.FindForm()?.Close();
            }
        }

        private void dgvKho_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // 1. Làm mới bảng lưới và ô tìm kiếm
            txtTimKiem.Clear();
            LoadData();

            // 2. Quét sạch khu vực THÔNG TIN CHI TIẾT
            txtMaLo.Clear();
            cboThuoc.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtSoLuongHienTai.Clear();
            txtSoLuongCanhBao.Clear();

            // Nếu bạn có đặt tên cho ô Loại thuốc là txtLoaiThuoc thì bỏ dấu // ở đầu dòng dưới đi nhé:
            // txtLoaiThuoc.Clear(); 

            dtpNSX.Value = DateTime.Now;
            dtpHSD.Value = DateTime.Now;

            cboNCC.SelectedIndex = -1;
            txtGiaNhap.Clear();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                string sql = string.Format(@"
                    SELECT k.MaLo, k.MaThuoc, k.MaNCC, t.TenThuoc, k.SoLuongTon, 
                           k.NgaySanXuat, k.NgayHetHan, k.GiaNhap, n.TenNCC
                    FROM Kho k
                    JOIN Thuoc t ON k.MaThuoc = t.MaThuoc
                    LEFT JOIN NhaCungCap n ON k.MaNCC = n.MaNCC
                    WHERE t.TenThuoc LIKE N'%{0}%' OR k.MaLo LIKE '%{0}%'", keyword);

                dgvKho.DataSource = DataProvider.Instance.ExecuteQuery(sql);
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Đảm bảo lưới có chứa 2 cột này trước khi xử lý để tránh lỗi văng form
            if (e.RowIndex >= 0
                && dgvKho.Columns.Contains("NgayHetHan")
                && dgvKho.Columns.Contains("SoLuongTon"))
            {
                var hanCell = dgvKho.Rows[e.RowIndex].Cells["NgayHetHan"];
                var slCell = dgvKho.Rows[e.RowIndex].Cells["SoLuongTon"];

                if (hanCell.Value != null && slCell.Value != null)
                {
                    DateTime hanSuDung;
                    int soLuongTon;

                    bool validDate = DateTime.TryParse(hanCell.Value.ToString(), out hanSuDung);
                    bool validSL = int.TryParse(slCell.Value.ToString(), out soLuongTon);

                    if (validDate && validSL)
                    {
                        // TRẠNG THÁI 1: ĐÃ HẾT HẠN (Màu Đỏ Nhạt) - Cấp bách nhất
                        if (hanSuDung.Date < DateTime.Now.Date)
                        {
                            dgvKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 192, 192);
                        }
                        // TRẠNG THÁI 2: SẮP HẾT HẠN TRONG 30 NGÀY (Màu Vàng Nhạt) - Cần đẩy hàng
                        else if (hanSuDung.Date <= DateTime.Now.Date.AddDays(30))
                        {
                            dgvKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192);
                        }
                        // TRẠNG THÁI 3: CẠN KHO <= 10 (Màu Xanh Dương Nhạt) - Cần nhập thêm
                        else if (soLuongTon <= 10)
                        {
                            dgvKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(192, 230, 255);
                        }
                        // TRẠNG THÁI 4: BÌNH THƯỜNG (Màu Trắng)
                        else
                        {
                            dgvKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            }
        }

        private void dgvKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvKho.Rows.Count)
            {
                DataGridViewRow row = dgvKho.Rows[e.RowIndex];

                // ================== THÔNG TIN CƠ BẢN ==================

                txtMaLo.Text =
                    row.Cells["MaLo"].Value?.ToString() ?? "";

                txtSoLuongHienTai.Text =
                    row.Cells["SoLuongTon"].Value?.ToString() ?? "0";

                txtGiaNhap.Text =
                    row.Cells["GiaNhap"].Value?.ToString() ?? "0";

                // ================== SỐ LƯỢNG CẢNH BÁO ==================

                if (dgvKho.Columns.Contains("SoLuongCanhBao")
                    && row.Cells["SoLuongCanhBao"].Value != DBNull.Value)
                {
                    txtSoLuongCanhBao.Text =
                        row.Cells["SoLuongCanhBao"].Value.ToString();
                }
                else
                {
                    txtSoLuongCanhBao.Text =
                    (
                        Convert.ToInt32(txtSoLuongHienTai.Text) <= 10
                    )
                    ? "Sắp hết hàng"
                    : "Ổn định";
                }

                // ================== SỐ LƯỢNG XUẤT ==================
                // KHÔNG clear nữa để khỏi mất dữ liệu

                txtSoLuong.Text =
                    row.Cells["SoLuongTon"].Value?.ToString() ?? "0";

                // ================== COMBO THUỐC ==================

                if (dgvKho.Columns.Contains("MaThuoc")
                    && row.Cells["MaThuoc"].Value != DBNull.Value)
                {
                    cboThuoc.SelectedValue =
                        row.Cells["MaThuoc"].Value.ToString();
                }
                else
                {
                    cboThuoc.SelectedIndex = -1;
                }

                // ================== COMBO NHÀ CUNG CẤP ==================

                if (dgvKho.Columns.Contains("MaNCC")
                    && row.Cells["MaNCC"].Value != DBNull.Value)
                {
                    cboNCC.SelectedValue =
                        row.Cells["MaNCC"].Value.ToString();
                }
                else
                {
                    cboNCC.SelectedIndex = -1;
                }

                // ================== NGÀY SẢN XUẤT ==================

                if (dgvKho.Columns.Contains("NgaySanXuat")
                    && row.Cells["NgaySanXuat"].Value != DBNull.Value)
                {
                    dtpNSX.Value =
                        Convert.ToDateTime(row.Cells["NgaySanXuat"].Value);
                }

                // ================== HẠN SỬ DỤNG ==================

                if (dgvKho.Columns.Contains("NgayHetHan")
                    && row.Cells["NgayHetHan"].Value != DBNull.Value)
                {
                    dtpHSD.Value =
                        Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
                }

                // ================== LOẠI THUỐC ==================
                // Nếu grid có cột LoaiThuoc thì tự hiện

                if (dgvKho.Columns.Contains("LoaiThuoc"))
                {
                    textBox4.Text =
                        row.Cells["LoaiThuoc"].Value?.ToString() ?? "";
                }

                // ================== FOCUS ==================

                txtSoLuong.Focus();
                txtSoLuong.SelectionStart = txtSoLuong.Text.Length;

                // ================== KHÓA CONTROL ==================

                txtMaLo.ReadOnly = true;
                txtSoLuong.ReadOnly = false;
                txtGiaNhap.ReadOnly = true;
                txtSoLuongHienTai.ReadOnly = true;
                txtSoLuongCanhBao.ReadOnly = true;

                cboThuoc.Enabled = false;
                cboNCC.Enabled = false;
                dtpNSX.Enabled = false;
                dtpHSD.Enabled = false;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtSoLuongCanhBao_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }


    }
}