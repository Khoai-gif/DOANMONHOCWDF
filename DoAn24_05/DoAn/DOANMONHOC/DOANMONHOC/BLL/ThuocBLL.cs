using DOANMONHOC.DAL;
using DocumentFormat.OpenXml.Bibliography;
using System.Data;

namespace DOANMONHOC.BLL
{
    public class ThuocBLL
    {
        Thuoc thuoc = new Thuoc();

        public  DataTable GetList()
        {
            return thuoc.GetAllThuoc();
        }

      
        public DataTable LayThongTinThuocNhanDien(string labelAI)
        {
            string searchKey = labelAI.ToLower().Trim();

          // MAPPING
            switch (searchKey)
            {
                case "cefixin": searchKey = "Cefixim"; break;
                case "decogen": searchKey = "Decolgen"; break;
                case "dexromethorphan": searchKey = "Dextromethorphan"; break;
                case "betadine": searchKey = "Betadine"; break;
                case "berberine": searchKey = "Berberin"; break;
                case "augmetin": searchKey = "Augmentin"; break;
                   
            }

           
            return thuoc.SearchThuoc(searchKey);
        }
        public DataTable GetLoaiThuoc() => thuoc.GetLoaiThuoc();

        public DataTable GetHinhAnh(string maThuoc) => thuoc.GetHinhAnhByMaThuoc(maThuoc);

        public void LuuAnhVaoDB(string maThuoc, string tenFile)
        {
            thuoc.InsertHinhAnh(maThuoc, tenFile);
        }
    }
}