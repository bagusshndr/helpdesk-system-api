namespace Helpdesk.Api.Entities
{
    public class RoleEntity
    {
        public ulong id { get; set; }
        public string code { get; set; } = default!;
        public string name { get; set; } = default!;
        public DateTime createdAt { get; set; }
    }
}
