using countryCRUD.models;
using countryCRUD.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace countryCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryApiController : Controller
    {
        private readonly AppDbContext _context;

        public CountryApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/country
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _context.Countries
                .Select(c => new CountryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Capital = c.Capital,
                    Population = c.Population,
                    Currency = c.Currency,
                    IsActive = c.IsActive,

                    TotalDonation = c.Donations
                        .Where(x => x.Status == "Success")
                        .Sum(x => (decimal?)x.Amount) ?? 0
                })
                .ToListAsync();

            return Ok(countries);
        }

        // GET: api/country/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);

            if (country == null)
                return NotFound();

            return Ok(country);
        }

        // POST: api/country
        [HttpPost]
        public async Task<IActionResult> CreateCountry(Country country)
        {
            _context.Countries.Add(country);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCountry),
                new { id = country.Id }, country);
        }

        // PUT: api/country/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCountry(int id, Country country)
        {
            if (id != country.Id)
                return BadRequest();

            _context.Entry(country).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/country/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);

            if (country == null)
                return NotFound();

            _context.Countries.Remove(country);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
