using countryCRUD.models;
using countryCRUD.services;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;

namespace countryCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public DonationController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("create-order")]
        public IActionResult CreateOrder(CreateOrderRequest request)
        {
            var key = _configuration["Razorpay:Key"];
            var secret = _configuration["Razorpay:Secret"];

            RazorpayClient client = new RazorpayClient(key, secret);

            Dictionary<string, object> options = new();

            options.Add("amount", request.Amount * 100);

            options.Add("currency", "INR");

            options.Add("receipt", Guid.NewGuid().ToString());

            Order order = client.Order.Create(options);

            return Ok(new
            {
                orderId = order["id"].ToString(),
                amount = request.Amount * 100,
                currency = "INR",
                key = key,
                countryId = request.CountryId
            });
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment(
    VerifyPaymentRequest request)
        {
            var secret = _configuration["Razorpay:Secret"];

            string payload =
                request.RazorpayOrderId + "|" +
                request.RazorpayPaymentId;

            using var hmac =
                new HMACSHA256(Encoding.UTF8.GetBytes(secret));

            byte[] hash =
                hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));

            string generatedSignature =
                BitConverter.ToString(hash)
                .Replace("-", "")
                .ToLower();

            if (generatedSignature != request.RazorpaySignature)
            {
                return BadRequest("Signature verification failed.");
            }

            Donation donation = new Donation
            {
                CountryId = request.CountryId,
                Amount = request.Amount,
                RazorpayOrderId = request.RazorpayOrderId,
                RazorpayPaymentId = request.RazorpayPaymentId,
                RazorpaySignature = request.RazorpaySignature,
                Status = "Success",
                DonationDate = DateTime.UtcNow
            };

            _context.Donations.Add(donation);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Donation Successful"
            });
        }



        public class CreateOrderRequest
        {
            public int CountryId { get; set; }

            public decimal Amount { get; set; }
        }
        public class VerifyPaymentRequest
        {
            public int CountryId { get; set; }

            public decimal Amount { get; set; }

            public string RazorpayOrderId { get; set; } = "";

            public string RazorpayPaymentId { get; set; } = "";

            public string RazorpaySignature { get; set; } = "";
        }
    }
}
