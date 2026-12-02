using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Services;
using SimpleERP.API.Models;
using System.Text;

namespace SimpleERP.API.Endpoints;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
}

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/chat")
            .WithTags("AI Chat")
            .RequireAuthorization();

        group.MapPost("/", async ([FromBody] ChatRequest request, ChatService chatService, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Tin nhắn không được để trống." });
            }

            // 1. Thu thập Context (Ngữ cảnh) từ DB bằng RAG cơ bản
            var deductions = await db.SalaryDeductions.Where(d => d.IsActive).ToListAsync();
            var departments = await db.Departments.Where(d => d.IsActive).ToListAsync();

            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("Bạn là 'Trợ lý Nhân sự SimpleERP', một AI thân thiện, chuyên nghiệp, thông minh, chuyên hỗ trợ nhân viên giải đáp các thắc mắc về nội quy công ty, cách sử dụng hệ thống phần mềm ERP.");
            contextBuilder.AppendLine("Nguyên tắc trả lời: Ngắn gọn, súc tích, đi thẳng vào trọng tâm, lịch sự, sử dụng tiếng Việt chuẩn. Format câu trả lời bằng Markdown để dễ đọc (dùng bullet points, in đậm).");
            contextBuilder.AppendLine("\nDưới đây là dữ liệu THỰC TẾ của công ty hiện tại mà bạn phải tuân thủ nghiêm ngặt để lấy thông tin trả lời nhân viên. Nếu nhân viên hỏi thông tin không có trong này, hãy nói là bạn chưa có thông tin đó:");
            
            contextBuilder.AppendLine("\n--- BẢNG PHẠT ĐI TRỄ / VẮNG MẶT ---");
            foreach (var d in deductions)
            {
                contextBuilder.AppendLine($"- Tên lỗi: {d.DeductionName}. Từ {d.MinLateMinutes} đến {d.MaxLateMinutes} phút. Số tiền phạt: {d.DeductionAmount:N0} VNĐ. (Ghi chú: {d.Description})");
            }

            contextBuilder.AppendLine("\n--- THÔNG TIN CÁC PHÒNG BAN ---");
            foreach (var d in departments)
            {
                contextBuilder.AppendLine($"- {d.DepartmentName} (Mã: {d.DepartmentCode}): Chức năng là {d.Description}. Số liên hệ: {d.Phone}");
            }

            contextBuilder.AppendLine("\n--- HƯỚNG DẪN SỬ DỤNG ERP DÀNH CHO NHÂN VIÊN ---");
            contextBuilder.AppendLine("- Cách xin nghỉ phép: Truy cập thanh menu bên trái chọn 'Yêu cầu của tôi' -> 'Tạo yêu cầu mới' -> Chọn loại 'Leave' (Nghỉ phép).");
            contextBuilder.AppendLine("- Cách báo hỏng tài sản: Truy cập 'Yêu cầu của tôi' -> 'Tạo yêu cầu mới' -> Chọn loại 'AssetFix' (Báo hỏng tài sản).");
            contextBuilder.AppendLine("- Cách đổi mật khẩu: Nhấn vào Avatar ở góc phải trên cùng -> 'Đổi mật khẩu'.");

            contextBuilder.AppendLine("\nQUAN TRỌNG: Luôn luôn kết thúc câu trả lời của bạn bằng cách đưa ra đúng 2 câu hỏi gợi ý tiếp theo mà người dùng có thể hỏi. Định dạng bắt buộc cho mỗi câu gợi ý là phải nằm trên một dòng mới và bắt đầu bằng chữ 'SUGGEST: ' (Ví dụ: SUGGEST: Quy định đi trễ là gì?). Không được giải thích thêm về phần gợi ý này.");

            string systemPrompt = contextBuilder.ToString();

            // 2. Gọi AI
            var answer = await chatService.GetChatResponseAsync(systemPrompt, request.Message);

            // 3. Trả kết quả
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Thành công",
                Data = new { reply = answer }
            });
        })
        .WithName("ChatWithAI")
        .WithDescription("Trò chuyện với Trợ lý ảo AI dựa trên dữ liệu ERP thực tế");
    }
}
