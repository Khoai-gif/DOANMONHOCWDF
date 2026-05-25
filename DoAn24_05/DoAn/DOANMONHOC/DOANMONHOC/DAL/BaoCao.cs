using Microsoft.Data.SqlClient;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class BaoCaoDAL
    {
        public static DataTable GetAll() => DataProvider.Instance.ExecuteQuery("SELECT * FROM BaoCao");

        public static bool Insert(string ma, string ten, string loai, string nguoi, string tt, string nd, decimal dt, int slt, int slk)
        {
            string sql = @"INSERT INTO BaoCao (MaBC, TenBaoCao, LoaiBaoCao, NguoiTao, TrangThai, NoiDungTomTat, DoanhThuDuKien, SoLuongThuoc, SoLuongKhach) 
                           VALUES (@ma, @ten, @loai, @nguoi, @tt, @nd, @dt, @slt, @slk)";
            SqlParameter[] param = {
                new("@ma", ma), new("@ten", ten), new("@loai", loai),
                new("@nguoi", nguoi), new("@tt", tt), new("@nd", nd),
                new("@dt", dt), new("@slt", slt), new("@slk", slk)
            };
            return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
        }

        public static bool Update(string ma, string ten, string loai, string nguoi, string tt, string nd, decimal dt, int slt, int slk)
        {
            string sql = @"UPDATE BaoCao SET TenBaoCao=@ten, LoaiBaoCao=@loai, NguoiTao=@nguoi, TrangThai=@tt, 
                           NoiDungTomTat=@nd, DoanhThuDuKien=@dt, SoLuongThuoc=@slt, SoLuongKhach=@slk WHERE MaBC=@ma";
            SqlParameter[] param = {
                new("@ma", ma), new("@ten", ten), new("@loai", loai),
                new("@nguoi", nguoi), new("@tt", tt), new("@nd", nd),
                new("@dt", dt), new("@slt", slt), new("@slk", slk)
            };
            return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
        }

        public static bool Delete(string ma) =>
            DataProvider.Instance.ExecuteNonQuery("DELETE FROM BaoCao WHERE MaBC=@ma", [new("@ma", ma)]) > 0;

        public static DataTable Search(string key) =>
            DataProvider.Instance.ExecuteQuery("SELECT * FROM BaoCao WHERE MaBC LIKE @k OR TenBaoCao LIKE @k", [new("@k", "%" + key + "%")]);
    }
}