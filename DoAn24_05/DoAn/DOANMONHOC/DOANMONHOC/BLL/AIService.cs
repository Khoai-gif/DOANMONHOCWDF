using DOANMONHOC.DAL;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DOANMONHOC.BLL
{
    public class AIService
    {
        private readonly Chatservices _chatDAL = new();

        public async Task<string> GuiCauHoiToiAI(string userPrompt)
        {
            // Tạo Payload theo đúng định dạng Gemini yêu cầu
            var payload = new
            {
                contents = new[]
                {
                    new {
                        parts = new[] {
                            new { text = $"Bạn là trợ lý ảo nhà thuốc. Nếu người dùng muốn xem doanh thu hoặc biểu đồ, hãy trả về CHÍNH XÁC từ khóa VE_BIEU_DO kèm lời chào. Câu hỏi: {userPrompt}" }
                        }
                    }
                }
            };

            // Gọi DAL thực hiện gửi request
            return await _chatDAL.PostToGemini(payload);
        }
    
}
}