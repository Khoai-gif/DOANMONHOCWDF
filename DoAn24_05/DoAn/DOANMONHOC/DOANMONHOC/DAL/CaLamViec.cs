using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DOANMONHOC.DAL
{
    public class CaLamViecDAL
    {
        
        public static DataTable GetAllCaLamViec()
        {
            try
            {
                return DataProvider.Instance.ExecuteQuery("SELECT * FROM CaLamViec");
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 2. Hàm Thêm mới
        public static bool Insert(string ma, string ten, TimeSpan bd, TimeSpan kt, string tt, string loai, string dk, int maxNV, string ts, DateTime ngay)
        {
            try
            {
                string sql = @"INSERT INTO CaLamViec (MaCa, TenCa, GioBatDau, GioKetThuc, TrangThai, LoaiCa, DinhKy, SoMaxNhanVien, TanSuat, NgayApDung) 
                               VALUES (@ma, @ten, @bd, @kt, @tt, @loai, @dk, @max, @ts, @ngay)";
                SqlParameter[] param = {
                    new("@ma", ma), new("@ten", ten), new("@bd", bd), new("@kt", kt),
                    new("@tt", tt), new("@loai", loai), new("@dk", dk),
                    new("@max", maxNV), new("@ts", ts), new("@ngay", ngay)
                };
                return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

      
        public static bool Update(string ma, string ten, TimeSpan bd, TimeSpan kt, string tt, string loai, string dk, int maxNV, string ts, DateTime ngay)
        {
            try
            {
                string sql = @"UPDATE CaLamViec SET TenCa=@ten, GioBatDau=@bd, GioKetThuc=@kt, TrangThai=@tt, 
                               LoaiCa=@loai, DinhKy=@dk, SoMaxNhanVien=@max, TanSuat=@ts, NgayApDung=@ngay WHERE MaCa=@ma";
                SqlParameter[] param = {
                    new("@ma", ma), new("@ten", ten), new("@bd", bd), new("@kt", kt),
                    new("@tt", tt), new("@loai", loai), new("@dk", dk),
                    new("@max", maxNV), new("@ts", ts), new("@ngay", ngay)
                };
                return DataProvider.Instance.ExecuteNonQuery(sql, param) > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 4. Hàm Xóa
        public static bool Delete(string ma) =>
            DataProvider.Instance.ExecuteNonQuery("DELETE FROM CaLamViec WHERE MaCa=@ma", [new("@ma", ma)]) > 0;

        // 5. Hàm Tìm kiếm
        public static DataTable Search(string key) =>
            DataProvider.Instance.ExecuteQuery("SELECT * FROM CaLamViec WHERE MaCa LIKE @k OR TenCa LIKE @k", [new("@k", "%" + key + "%")]);
    }
}