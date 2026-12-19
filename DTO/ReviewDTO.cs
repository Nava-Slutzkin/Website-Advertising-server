namespace DTO
{
    public class ReviewDTO
    {
        public int Id { get; set; }
        public int Stars { get; set; }
        public string Text { get; set; } = "";
        public int BusinessId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public int BusinessOwnerId { get; set; }
    }
}