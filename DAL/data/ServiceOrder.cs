namespace DAL.data
{
    public class ServiceOrder
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }

        public string EventType { get; set; } = "";   
        public string Notes { get; set; } = "";      
        public string Status { get; set; } = "Pending";

        public int BusinessId { get; set; }
        public Business Business { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int? LocationId { get; set; }
        public Location? Location { get; set; }
    }
}