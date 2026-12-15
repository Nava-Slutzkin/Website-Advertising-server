namespace DAL.data
{
    public class Business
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
        public BusinessCategory Category { get; set; }

        public int ManagerId { get; set; }
        public User Manager { get; set; }

        public List<Files> Files { get; set; } = new();
        public List<ServiceOrder> ServiceOrders { get; set; } = new(); 
        public List<Review> Reviews { get; set; } = new();
    }
}