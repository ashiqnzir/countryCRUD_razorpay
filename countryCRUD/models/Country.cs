using System.ComponentModel.DataAnnotations;

namespace countryCRUD.models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Capital { get; set; }

        public long Population { get; set; }

        [MaxLength(100)]
        public string? Currency { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}
