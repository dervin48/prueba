using HelpDesk.Domain.Common;

namespace HelpDesk.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();

    public ICollection<Category> Categories { get; set; } = new List<Category>();

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}