using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSRM.IdentityServer.Application.Interfaces;
using SSRM.IdentityServer.Application.DTOs;
namespace SSRM.IdentityServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;   
        public   CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet]
        public  async Task<IActionResult> GetAllA()
        {
            var countries = await _countryService.GetAllAsync();
            return Ok(countries);
        }

        [HttpGet("{id}")]
        public  async Task<IActionResult> GetById(int id)
        {
            var country = await _countryService.GetByIdAsync(id);
            if (country == null)
                return NotFound();
            return Ok(country);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CountryDto countryDto)
        {
            var country = await _countryService.AddAsync(countryDto);
            return Ok(country);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CountryDto countryDto)
        {
            var country= await _countryService.UpdateAsync(id, countryDto);
            if(country == null)
                return NotFound();
            return Ok(country);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var country = await _countryService.DeleteAsync(id);
            if (country == null)
                return NotFound();
            return Ok("Country deleted successfully.");
        }
    }
}
