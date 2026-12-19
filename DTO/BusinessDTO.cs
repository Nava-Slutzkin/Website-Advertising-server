namespace DTO
{
    public class BusinessDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string City { get; set; } = "";
        public int YearsOfExperience { get; set; }
        public bool IsVerified { get; set; }
        public decimal PriceStart { get; set; }
        public decimal PriceEnd { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public int ManagerId { get; set; }
        public List<FileDTO> Files { get; set; } = new();
    }
}