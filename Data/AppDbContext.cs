using Helpdesk.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Helpdesk.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UserEntity> users => Set<UserEntity>();
        public DbSet<RoleEntity> roles => Set<RoleEntity>();
        public DbSet<UserRoleEntity> user_roles => Set<UserRoleEntity>();

        public DbSet<TicketEntity> tickets => Set<TicketEntity>();
        public DbSet<TicketCommentEntity> ticket_comments => Set<TicketCommentEntity>();
        public DbSet<TicketStatusHistoryEntity> ticket_status_history => Set<TicketStatusHistoryEntity>();
        public DbSet<TicketAssignmentHistoryEntity> ticket_assignment_history => Set<TicketAssignmentHistoryEntity>();
        public DbSet<TicketAttachmentEntity> ticket_attachments => Set<TicketAttachmentEntity>();
        public DbSet<SlaRuleEntity> sla_rules => Set<SlaRuleEntity>();


        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<UserEntity>(e =>
            {
                e.ToTable("users");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.Property(x => x.email).HasMaxLength(255).IsRequired();
                e.HasIndex(x => x.email).IsUnique();
                e.Property(x => x.fullName).HasMaxLength(150).IsRequired();
                e.Property(x => x.passwordHash).HasMaxLength(255);
                e.Property(x => x.isActive).HasDefaultValue(true);
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.updatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            b.Entity<RoleEntity>(e =>
            {
                e.ToTable("roles");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.Property(x => x.code).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.code).IsUnique();
                e.Property(x => x.name).HasMaxLength(100).IsRequired();
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            b.Entity<UserRoleEntity>(e =>
            {
                e.ToTable("user_roles");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.userId);
                e.HasIndex(x => x.roleId);
                e.HasIndex(x => new { x.userId, x.roleId }).IsUnique();
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // TICKETS
            b.Entity<TicketEntity>(e =>
            {
                e.ToTable("tickets");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.requesterId);
                e.HasIndex(x => x.currentAssigneeId);
                e.Property(x => x.title).HasMaxLength(200).IsRequired();
                e.Property(x => x.description).IsRequired();
                e.Property(x => x.priorityCode).HasMaxLength(30).IsRequired();
                e.Property(x => x.statusCode).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.statusCode);
                e.HasIndex(x => x.priorityCode);
                e.HasIndex(x => x.dueDate);
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.updatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // COMMENTS
            b.Entity<TicketCommentEntity>(e =>
            {
                e.ToTable("ticket_comments");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.ticketId);
                e.HasIndex(x => x.authorId);
                e.Property(x => x.body).IsRequired();
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // STATUS HISTORY
            b.Entity<TicketStatusHistoryEntity>(e =>
            {
                e.ToTable("ticket_status_history");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.ticketId);
                e.HasIndex(x => x.changedBy);
                e.HasIndex(x => x.newStatus);
                e.Property(x => x.changedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.newStatus).HasMaxLength(30).IsRequired();
            });

            // ASSIGNMENT HISTORY
            b.Entity<TicketAssignmentHistoryEntity>(e =>
            {
                e.ToTable("ticket_assignment_history");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.ticketId);
                e.HasIndex(x => x.assigneeId);
                e.HasIndex(x => x.assignedBy);
                e.Property(x => x.assignedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // ATTACHMENTS
            b.Entity<TicketAttachmentEntity>(e =>
            {
                e.ToTable("ticket_attachments");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.ticketId);
                e.HasIndex(x => x.uploadedBy);
                e.Property(x => x.fileName).HasMaxLength(255).IsRequired();
                e.Property(x => x.storagePath).HasMaxLength(500).IsRequired();
                e.Property(x => x.uploadedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // SLA RULES
            b.Entity<SlaRuleEntity>(e =>
            {
                e.ToTable("sla_rules");
                e.HasKey(x => x.id);
                e.Property(x => x.id).ValueGeneratedOnAdd();
                e.Property(x => x.priorityCode).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.priorityCode).IsUnique();
                e.Property(x => x.createdAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.updatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
