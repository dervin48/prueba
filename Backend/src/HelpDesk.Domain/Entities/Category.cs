using HelpDesk.Domain.Common;

namespace HelpDesk.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public Guid OrganizationId { get; set; }

    public Organization Organization { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}