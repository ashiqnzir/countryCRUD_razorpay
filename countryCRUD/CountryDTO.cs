namespace countryCRUD
{
    public class CountryDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Code { get; set; } = "";

        public string Capital { get; set; } = "";

        public long Population { get; set; }

        public string Currency { get; set; } = "";

        public bool IsActive { get; set; }

        public decimal TotalDonation { get; set; }
    }
}
