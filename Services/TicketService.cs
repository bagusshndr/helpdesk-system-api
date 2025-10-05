using Helpdesk.Api.Dtos.Tickets;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Models.Tickets;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;

namespace Helpdesk.Api.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly ITicketStatusHistoryRepository _statusRepo;
        private readonly ITicketAssignmentHistoryRepository _assignRepo;
        private readonly ITicketCommentRepository _commentRepo;
        private readonly ITicketAttachmentRepository _attachRepo;
        private readonly ISlaRuleRepository _slaRepo;

        public TicketService(
            ITicketRepository ticketRepo,
            ITicketStatusHistoryRepository statusRepo,
            ITicketAssignmentHistoryRepository assignRepo,
            ITicketCommentRepository commentRepo,
            ITicketAttachmentRepository attachRepo,
            ISlaRuleRepository slaRepo)
        {
            _ticketRepo = ticketRepo;
            _statusRepo = statusRepo;
            _assignRepo = assignRepo;
            _commentRepo = commentRepo;
            _attachRepo = attachRepo;
            _slaRepo = slaRepo;
        }

        public async Task<(List<TicketModel> data, int total)> GetAllAsync(int page, int size, string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId)
        {
            var list = await _ticketRepo.GetAllAsync(page, size, search, status, priority, assigneeId, requesterId);
            var total = await _ticketRepo.CountAsync(search, status, priority, assigneeId, requesterId);
            return (list.Select(Map).ToList(), total);
        }

        public async Task<TicketModel?> GetByIdAsync(ulong id)
        {
            var e = await _ticketRepo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<TicketModel> CreateAsync(TicketCreateDto dto)
        {
            var entity = new TicketEntity
            {
                requesterId = dto.requesterId,
                title = dto.title.Trim(),
                description = dto.description,
                priorityCode = dto.priorityCode ?? "MEDIUM",
                statusCode = "OPEN",
                category = dto.category,
                dueDate = dto.dueDate
            };

            // jika dueDate null, hitung dari SLA
            if (entity.dueDate == null)
            {
                var sla = await _slaRepo.GetByPriorityAsync(entity.priorityCode);
                if (sla != null && sla.targetHours > 0)
                    entity.dueDate = DateTime.UtcNow.AddHours(sla.targetHours);
            }

            var created = await _ticketRepo.CreateAsync(entity);

            // catat status history initial
            await _statusRepo.CreateAsync(new TicketStatusHistoryEntity
            {
                ticketId = created.id,
                oldStatus = null,
                newStatus = "OPEN",
                changedBy = dto.requesterId,
                note = "Ticket created",
                changedAt = DateTime.UtcNow
            });

            return Map(created);
        }

        public async Task<TicketModel?> UpdateAsync(ulong id, TicketUpdateDto dto)
        {
            var e = await _ticketRepo.GetByIdAsync(id);
            if (e == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.title)) e.title = dto.title.Trim();
            if (!string.IsNullOrWhiteSpace(dto.description)) e.description = dto.description;
            if (!string.IsNullOrWhiteSpace(dto.priorityCode))
            {
                e.priorityCode = dto.priorityCode;
                // optional: update dueDate sesuai SLA kalau belum closed
                if (e.closedAt == null)
                {
                    var sla = await _slaRepo.GetByPriorityAsync(e.priorityCode);
                    if (sla != null && sla.targetHours > 0 && e.createdAt != default)
                        e.dueDate = e.createdAt.AddHours(sla.targetHours);
                }
            }
            if (!string.IsNullOrWhiteSpace(dto.category)) e.category = dto.category;
            if (dto.dueDate.HasValue) e.dueDate = dto.dueDate;

            await _ticketRepo.UpdateAsync(e);
            return Map(e);
        }

        public async Task AssignAsync(ulong id, TicketAssignDto dto)
        {
            var e = await _ticketRepo.GetByIdAsync(id);
            if (e == null) throw new KeyNotFoundException("Ticket not found.");

            // tutup assignment aktif sebelumnya
            await _assignRepo.CloseOpenAssignmentAsync(id);

            // set assignee
            e.currentAssigneeId = dto.assigneeId;
            await _ticketRepo.UpdateAsync(e);

            await _assignRepo.CreateAsync(new TicketAssignmentHistoryEntity
            {
                ticketId = id,
                assigneeId = dto.assigneeId,
                assignedBy = dto.assignedBy,
                note = dto.note,
                assignedAt = DateTime.UtcNow
            });
        }

        public async Task ChangeStatusAsync(ulong id, TicketStatusChangeDto dto)
        {
            var e = await _ticketRepo.GetByIdAsync(id);
            if (e == null) throw new KeyNotFoundException("Ticket not found.");

            var old = e.statusCode;
            e.statusCode = dto.newStatus;

            if (dto.newStatus.Equals("CLOSED", StringComparison.OrdinalIgnoreCase))
                e.closedAt = DateTime.UtcNow;

            await _ticketRepo.UpdateAsync(e);

            await _statusRepo.CreateAsync(new TicketStatusHistoryEntity
            {
                ticketId = id,
                oldStatus = old,
                newStatus = dto.newStatus,
                changedBy = dto.changedBy,
                note = dto.note,
                changedAt = DateTime.UtcNow
            });
        }

        public async Task<TicketCommentModel> AddCommentAsync(ulong ticketId, CommentCreateDto dto)
        {
            // (opsional: validasi ticket exists)
            var c = await _commentRepo.CreateAsync(new TicketCommentEntity
            {
                ticketId = ticketId,
                authorId = dto.authorId,
                body = dto.body,
                createdAt = DateTime.UtcNow
            });
            return new TicketCommentModel
            {
                id = c.id,
                ticketId = c.ticketId,
                authorId = c.authorId,
                body = c.body,
                createdAt = c.createdAt
            };
        }

        public async Task<TicketAttachmentModel> AddAttachmentAsync(ulong ticketId, AttachmentCreateDto dto)
        {
            var a = await _attachRepo.CreateAsync(new TicketAttachmentEntity
            {
                ticketId = ticketId,
                uploadedBy = dto.uploadedBy,
                fileName = dto.fileName,
                mimeType = dto.mimeType,
                sizeBytes = dto.sizeBytes,
                storagePath = dto.storagePath,
                uploadedAt = DateTime.UtcNow
            });
            return new TicketAttachmentModel
            {
                id = a.id,
                ticketId = a.ticketId,
                uploadedBy = a.uploadedBy,
                fileName = a.fileName,
                mimeType = a.mimeType,
                sizeBytes = a.sizeBytes,
                storagePath = a.storagePath,
                uploadedAt = a.uploadedAt
            };
        }

        private static TicketModel Map(TicketEntity e) => new()
        {
            id = e.id,
            requesterId = e.requesterId,
            currentAssigneeId = e.currentAssigneeId,
            title = e.title,
            description = e.description,
            priorityCode = e.priorityCode,
            statusCode = e.statusCode,
            category = e.category,
            dueDate = e.dueDate,
            closedAt = e.closedAt,
            createdAt = e.createdAt,
            updatedAt = e.updatedAt
        };
    }
}
