using System.ComponentModel.DataAnnotations;

namespace SSD_Lab1EB.Models
{
    public class Company
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Years In Business")]
        [Range(0, 200)]
        public int YearsInBusiness { get; set; }

        [Required]
        [StringLength(200)]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        [RegularExpression(@"^https?://.+", ErrorMessage = "Please enter a valid URL starting with http:// or https://")]
        [DataType(DataType.Url)]
        public string Website { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Province { get; set; }

    }
}
