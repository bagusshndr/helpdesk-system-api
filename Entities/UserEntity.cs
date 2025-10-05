namespace Helpdesk.Api.Entities
{
    public class UserEntity
    {
        public ulong id { get; set; }
        public string email { get; set; } = default!;
        public string fullName { get; set; } = default!;
        public string? passwordHash { get; set; }
        public bool isActive { get; set; } = true;
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
