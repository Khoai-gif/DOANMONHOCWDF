using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using DOANMONHOC.Models;

namespace DOANMONHOC.DAL
{
    public class ThongKeRepository
    {
       
        readonly string _connectionString = @"Data Source=(local)\SQLEXPRESS;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True";

        public List<DoanhThuModel> LayDoanhThuTheoThang()
        {
            List<DoanhThuModel> danhSach = [];

         
            string query = @"SELECT Thang, DoanhThu FROM View_DoanhThuTheoThang ORDER BY Thang"; 
            
          

            using (SqlConnection con = new(_connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new(query, con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                     
                        danhSach.Add(new DoanhThuModel
                        {
                            Thang = Convert.ToInt32(dr["Thang"]),
                            DoanhThu = Convert.ToDecimal(dr["DoanhThu"])
                        });
                    }
                }
                catch (Exception)
                {
                    throw; 
                }
            }
            return danhSach;
        }
    }
}