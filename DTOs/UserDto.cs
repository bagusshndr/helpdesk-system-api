namespace Helpdesk.Api.DTOs
{
    public class UserCreateDto
    {
        public string email { get; set; } = default!;
        public string fullName { get; set; } = default!;
        public string? password { get; set; }
        public bool? isActive { get; set; }
    }

    public class UserUpdateDto
    {
        public string? fullName { get; set; }
        public string? password { get; set; }
        public bool? isActive { get; set; }
    }

    public class UserReadDto
    {
        public long id { get; set; }
        public string email { get; set; }
        public string fullName { get; set; }
        public bool isActive { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
