using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Models;
using System.Security.Claims;

namespace SimpleERP.API.Endpoints;

public static class InternalChatEndpoints
{
    public static void MapInternalChatEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/internal-chat").RequireAuthorization();

        // Lấy danh sách nhân viên để nhắn tin (trừ bản thân)
        group.MapGet("/users", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var currentUserIdStr = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(currentUserIdStr, out int currentUserId))
            {
                return Results.Unauthorized();
            }

            var unreadCounts = await db.ChatMessages
                .Where(m => m.ReceiverId == currentUserId && !m.IsRead)
                .GroupBy(m => m.SenderId)
                .Select(g => new { SenderId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SenderId, x => x.Count);

            var users = await db.Employees
                .Where(e => e.EmployeeId != currentUserId && e.IsActive)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.FullName,
                    e.Email,
                    DepartmentName = e.Department.DepartmentName
                })
                .ToListAsync();

            var result = users.Select(u => new
            {
                u.EmployeeId,
                u.FullName,
                u.Email,
                u.DepartmentName,
                UnreadCount = unreadCounts.ContainsKey(u.EmployeeId) ? unreadCounts[u.EmployeeId] : 0
            }).ToList();

            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Data = result
            });
        })
        .WithName("GetChatUsers")
        .WithDescription("Lấy danh sách người dùng để nhắn tin");

        // Lấy lịch sử nhắn tin giữa user hiện tại và 1 user khác
        group.MapGet("/history/{otherUserId}", async (int otherUserId, ClaimsPrincipal user, AppDbContext db) =>
        {
            var currentUserIdStr = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(currentUserIdStr, out int currentUserId))
            {
                return Results.Unauthorized();
            }

            var messages = await db.ChatMessages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                            (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Data = messages
            });
        })
        .WithName("GetChatHistory")
        .WithDescription("Lấy lịch sử tin nhắn với 1 người dùng");

        // Đánh dấu tin nhắn đã đọc
        group.MapPut("/read/{senderId}", async (int senderId, ClaimsPrincipal user, AppDbContext db) =>
        {
            var currentUserIdStr = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(currentUserIdStr, out int currentUserId))
            {
                return Results.Unauthorized();
            }

            var unreadMessages = await db.ChatMessages
                .Where(m => m.SenderId == senderId && m.ReceiverId == currentUserId && !m.IsRead)
                .ToListAsync();

            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.IsRead = true;
                }
                await db.SaveChangesAsync();
            }

            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đã cập nhật trạng thái đã đọc"
            });
        })
        .WithName("MarkChatAsRead")
        .WithDescription("Đánh dấu tin nhắn từ một người là đã đọc");
    }
}
