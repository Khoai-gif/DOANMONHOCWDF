using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DOANMONHOC.DAL
{
    public class Chatservices
    {
        private readonly string apiKey = "AIzaSyAkRHqJ3EGR3RTj4JyUfQj-X7orD6Gvq6Q";
        private readonly string baseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-lite-latest:generateContent";

        // Dùng static để dùng chung một đường ống kết nối, tránh tràn Socket
        private static readonly HttpClient _httpClient = new HttpClient();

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
               
                    return data["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString() ?? "Không nhận được phản hồi.";
                }

                return $"Lỗi API ({response.StatusCode}): {resJson}";
            }
            catch (Exception ex)
            {
                return $"Lỗi kết nối: {ex.Message}";
            }
        }
    }
}