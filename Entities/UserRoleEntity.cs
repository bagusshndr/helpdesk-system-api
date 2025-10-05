namespace Helpdesk.Api.Entities
{
    public class UserRoleEntity
    {
        public ulong id { get; set; }
        public ulong userId { get; set; }
        public ulong roleId { get; set; }
        public DateTime createdAt { get; set; }
    }
}
