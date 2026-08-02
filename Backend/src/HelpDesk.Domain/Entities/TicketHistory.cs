using HelpDesk.Domain.Common;

namespace HelpDesk.Domain.Entities;

public class TicketHistory : BaseEntity
{
    public Guid TicketId { get; set; }

    public Ticket Ticket { get; set; } = null!;

    public string Action { get; set; } = string.Empty;

    public string? Comment { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;
}