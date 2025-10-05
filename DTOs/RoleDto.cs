namespace Helpdesk.Api.DTOs
{
    public class RoleCreateDto
    {
        public string code { get; set; } = default!;
        public string name { get; set; } = default!;
    }

    public class RoleUpdateDto
    {
        public string? name { get; set; }
    }
}
