using System.ComponentModel.DataAnnotations;

namespace DAL.data
{
    public class Review
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Stars { get; set; }
        public string Text { get; set; } = "";

        public int BusinessId { get; set; }
        public Business Business { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int BusinessOwnerId { get; set; }
        public User BusinessOwner { get; set; }
    }
}