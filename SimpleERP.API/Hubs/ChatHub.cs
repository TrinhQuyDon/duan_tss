using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using System.Security.Claims;

namespace SimpleERP.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _db;

    public ChatHub(AppDbContext db)
    {
        _db = db;
    }

    public async Task SendMessage(int receiverId, string content)
    {
        var senderIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(senderIdStr) || !int.TryParse(senderIdStr, out int senderId))
        {
            return;
        }

        var message = new ChatMessageEntity
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            SentAt = DateTime.UtcNow
        };

        _db.ChatMessages.Add(message);
        await _db.SaveChangesAsync();

        // Broadcast to the receiver
        await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", message);
        
        // Also broadcast back to the sender so their UI updates immediately
        await Clients.User(senderId.ToString()).SendAsync("ReceiveMessage", message);
    }
}
