using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
namespace SimpleERP.API.Endpoints;
public static class PositionEndpoints
{
    public static void MapPositionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/positions")
            .WithTags("Positions");
        group.MapGet("/", async (AppDbContext db) =>
        {
            var positions = await db.Positions
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Level)
                .Select(p => new
                {
                    p.PositionId,
                    p.PositionCode,
                    p.PositionName,
                    p.Description,
                    p.BaseSalary,
                    p.Level,
                    p.IsActive
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách chức vụ thành công",
                Data = positions
            });
        })
        .WithName("GetAllPositions")
        .WithDescription("Lấy danh sách tất cả chức vụ đang hoạt động");
    }
}
