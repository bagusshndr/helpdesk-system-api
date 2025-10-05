namespace Helpdesk.Api.Models.Users
{
    public class UserModel
    {
        public ulong id { get; set; }
        public string email { get; set; } = default!;
        public string fullName { get; set; } = default!;
        public bool isActive { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
