namespace DTO
{
    public class UserWriteDTO
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public bool Role { get; set; }
        public string PasswordHash { get; set; } = "";
    }
}
