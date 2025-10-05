namespace Helpdesk.Api.Models.Roles
{
    public class RoleModel
    {
        public ulong id { get; set; }
        public string code { get; set; } = default!;
        public string name { get; set; } = default!;
        public DateTime createdAt { get; set; }
    }
}
