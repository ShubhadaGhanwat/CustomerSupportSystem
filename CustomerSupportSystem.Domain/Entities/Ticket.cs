using System;
using System.Collections.Generic;
using System.Text;
using CustomerSupportSystem.Domain.Enums;

namespace CustomerSupportSystem.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public Guid CreatedById { get; set; }
        public Guid? AssignedToId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public DateTime ResolvedAt { get; set; }
        public ApplicationUser CreatedBy { get; set; } = null!;
        public ApplicationUser? AssignedTo { get; set; }

        public ICollection<TicketComment> Comments { get; set; } 
            = new List<TicketComment>();



    }
}
