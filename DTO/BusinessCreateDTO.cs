using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class BusinessCreateDTO
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string City { get; set; } = "";
        public int YearsOfExperience { get; set; }
        public bool IsVerified { get; set; }
        public decimal PriceStart { get; set; }
        public decimal PriceEnd { get; set; }
        public int CategoryId { get; set; }
        public int ManagerId { get; set; }

        [Required]
        public IFormFile? ImageFile { get; set; }
    }
}
