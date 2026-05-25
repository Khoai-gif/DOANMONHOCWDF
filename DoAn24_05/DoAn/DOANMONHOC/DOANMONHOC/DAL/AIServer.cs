using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DOANMONHOC.DAL
{
    public class AIServer
    {
        // Dùng Key mới nhất bạn vừa tạo
        private readonly string apiKey = "AIzaSyA55sp1ij_I5iVdhndpnPPfN1zoW7wPshY";

        // FIX URL: Thêm v1beta và dấu : trước generateContent
        private readonly string baseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        private static readonly HttpClient _httpClient = new();

        public async Task<string> PostToGemini(object payload)
        {
            try
            {
                string url = $"{baseUrl}?key={apiKey}";
                string jsonPayload = JsonConvert.SerializeObject(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var resJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    JObject data = JObject.Parse(resJson);
                    // Trích xuất text từ cấu trúc JSON chuẩn của Gemini
                    return data["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString() ?? "Không nhận được phản hồi.";
                }

                // Nếu lỗi, trả về mã lỗi để debug
                return $"Lỗi API ({response.StatusCode})";
            }
            catch (Exception ex)
            {
                return $"Lỗi kết nối: {ex.Message}";
            }
        }
    }
}
