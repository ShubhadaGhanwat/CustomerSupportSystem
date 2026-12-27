using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CustomerSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomerSupportSystem.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser,IdentityRole<Guid>,Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
       {
        }
            public DbSet<Ticket> Tickets { get; set; }
            public DbSet<TicketComment> TicketComments { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedBy)
                .WithMany()
                .HasForeignKey(t => t.CreatedById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedTo)
                .WithMany()
                .HasForeignKey(t => t.AssignedToId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.User)
                .WithMany()
                .HasForeignKey(tc => tc.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }


    }
}


/*
 Understand the new code
- Entity<TicketComment>() — configure the TicketComment entity.
- HasOne(tc => tc.Ticket) — each comment belongs to one ticket.
- WithMany(t => t.Comments) — one ticket can have many comments.
- HasForeignKey(tc => tc.TicketId) — TicketId connects the comment to its ticket.
- OnDelete(DeleteBehavior.Restrict) — SQL Server will prevent deleting a ticket while comments are linked to it.
 
 */
