using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace countryCRUD.models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        public int CountryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string RazorpayOrderId { get; set; } = "";

        public string RazorpayPaymentId { get; set; } = "";

        public string RazorpaySignature { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;

        public Country Country { get; set; } = null!;
    }
}
