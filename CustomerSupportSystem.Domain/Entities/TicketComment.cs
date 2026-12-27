using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerSupportSystem.Domain.Entities
{
    public class TicketComment
    {
        public Guid Id { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public Guid TicketId { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Ticket Ticket { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

    }
}
