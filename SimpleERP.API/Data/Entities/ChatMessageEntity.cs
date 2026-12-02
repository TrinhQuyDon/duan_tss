using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleERP.API.Data.Entities;

[Table("ChatMessages")]
public class ChatMessageEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int SenderId { get; set; }

    [Required]
    public int ReceiverId { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; } = false;

    [ForeignKey("SenderId")]
    public virtual EmployeeEntity? Sender { get; set; }

    [ForeignKey("ReceiverId")]
    public virtual EmployeeEntity? Receiver { get; set; }
}
