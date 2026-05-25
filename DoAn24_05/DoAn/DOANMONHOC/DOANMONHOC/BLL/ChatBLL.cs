using System;
using System.Threading.Tasks;
using DOANMONHOC.DAL;

namespace DOANMONHOC.BLL
{
    public class ChatBLL
    {
      
        private readonly Chatservices _repo = new();

     
        public async Task<string> LayPhanHoiTuAI(string cauHoi)
        {
            if (string.IsNullOrWhiteSpace(cauHoi))
                return "Nội dung câu hỏi không được để trống.";

       
            var payload = new
            {
                contents = new[]
                {
                    new { role = "user", parts = new[] { new { text = cauHoi } } }
                }
            };

            return await _repo.PostToGemini(payload);
        }

    
        public async Task<string> TuVanQuaHinhAnh(string base64Image)
        {
            if (string.IsNullOrEmpty(base64Image))
                return "Không tìm thấy dữ liệu hình ảnh.";

          
            string promptYeuCau = "Bạn là một dược sĩ chuyên nghiệp. Hãy phân tích hình ảnh thuốc này, " +
                                 "cho biết tên và công dụng ngắn gọn. Lưu ý: Luôn kèm lời khuyên dùng theo chỉ định bác sĩ.";

            var payload = new
            {
                contents = new[] {
                    new {
                        parts = new object[] {
                            new { text = promptYeuCau },
                            new { inline_data = new { mime_type = "image/jpeg", data = base64Image } }
                        }
                    }
                }
            };

            return await _repo.PostToGemini(payload);
        }
    }
}