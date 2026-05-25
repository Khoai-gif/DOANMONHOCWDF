#nullable disable

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace DOANMONHOC.Services
{
    public class ThoiTietNgay
    {
        public DateTime Ngay { get; set; }
        public float NhietDo { get; set; }
        public float DoAm { get; set; }
    }

    public class WeatherApiService
    {
        // Tọa độ Hà Nội
        private readonly string _lat = "21.0285";
        private readonly string _lon = "105.8542";

        // ====================================================================
        // HÀM 1: Lấy thời tiết 365 ngày của năm 2025 (Dùng 1 lần để Train ML.NET)
        // ====================================================================
        public async Task<List<ThoiTietNgay>> LayToanBoThoiTiet2025Async()
        {
            List<ThoiTietNgay> danhSach = new List<ThoiTietNgay>();
            string url = $"https://archive-api.open-meteo.com/v1/archive?latitude={_lat}&longitude={_lon}&start_date=2025-01-01&end_date=2025-12-31&daily=temperature_2m_mean,relative_humidity_2m_mean&timezone=Asia%2FBangkok";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JObject data = JObject.Parse(json);

                    JArray dates = (JArray)data["daily"]["time"];
                    JArray temps = (JArray)data["daily"]["temperature_2m_mean"];
                    JArray humidities = (JArray)data["daily"]["relative_humidity_2m_mean"];

                    for (int i = 0; i < dates.Count; i++)
                    {
                        if (temps[i].Type != JTokenType.Null && humidities[i].Type != JTokenType.Null)
                        {
                            danhSach.Add(new ThoiTietNgay
                            {
                                Ngay = DateTime.Parse(dates[i].ToString()),
                                NhietDo = temps[i].Value<float>(),
                                DoAm = humidities[i].Value<float>()
                            });
                        }
                    }
                }
            }
            return danhSach;
        }

        // ====================================================================
        // HÀM 2: Lấy thời tiết hiện tại (Dùng liên tục khi bấm nút Dự Đoán)
        // ====================================================================
        public async Task<(float NhietDo, float DoAm)> LayThoiTietHienTaiAsync()
        {
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={_lat}&longitude={_lon}&current=temperature_2m,relative_humidity_2m&timezone=Asia%2FBangkok";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JObject data = JObject.Parse(json);

                        float temp = data["current"]["temperature_2m"].Value<float>();
                        float humidity = data["current"]["relative_humidity_2m"].Value<float>();

                        return (temp, humidity);
                    }
                }
            }
            catch (Exception) { /* Lỗi mạng */ }

            return (28f, 75f); // Dự phòng khi rớt mạng
        }
    }
}