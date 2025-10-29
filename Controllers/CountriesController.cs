using CountryExchangeAPI.Dto;
using CountryExchangeAPI.Entity;
using CountryExchangeAPI.Repositories;
using CountryExchangeAPI.Services;
using CountryExchangeAPI.Services.ExternalServices;
using Microsoft.AspNetCore.Mvc;

namespace CountryExchangeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController(ICountryRepository _countryRepository, ICountryService _countryService, ICountryRefreshService _countryRefreshService, IExchangeRateService _exchangeRateService, ILogger<Country>_logger) : ControllerBase
    {
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshCountries(CancellationToken cancellationToken)
        {
            try
            {
                await _countryRefreshService.RefreshCountriesAsync(cancellationToken);
                return Ok(new { message = "Countries have been refreshed successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing countries");
                return StatusCode(500, new { error = "An error occurred while refreshing countries." });
            }
        }

        [HttpPost("update-exchange")]
        public async Task<IActionResult> UpdateExchangeRates(CancellationToken cancellationToken)
        {
            try
            {
                await _exchangeRateService.UpdateExchangeRatesAsync(cancellationToken);
                return Ok(new { message = "Exchange rates updated successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating exchange rates");
                return StatusCode(500, new { error = "An error occurred while updating exchange rates." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CreateCountryDto dto, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.CurrencyCode))
            {
                return BadRequest(new
                {
                    error = "Validation failed",
                    details = new { currency_code = "is required" }
                });
            }

            await _countryService.CreateCountryAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetByName), new { name = dto.Name }, dto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var countries = await _countryService.GetAllCountriesAsync(cancellationToken);
            return Ok(countries);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetByName(string name, CancellationToken cancellationToken)
        {
            var country = await _countryService.GetCountryByNameAsync(name, cancellationToken);
            if (country == null)
                return NotFound(new { error = "Country not found" });

            return Ok(country);
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetTotalCount(CancellationToken cancellationToken)
        {
            var total = await _countryService.GetTotalCountriesAsync(cancellationToken);
            return Ok(new { total_countries = total });
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardSummary(CancellationToken cancellationToken)
        {
            var totalCountries = await _countryRepository.GetTotalCountAsync(cancellationToken);
            var regions = await _countryRepository.GetAllRegionsAsync(cancellationToken);
            var avgExchangeRate = await _countryRepository.GetAverageExchangeRateAsync(cancellationToken);
            var missingCurrency = await _countryRepository.CountWithoutCurrencyAsync(cancellationToken);

            var summary = new
            {
                TotalCountries = totalCountries,
                TotalRegions = regions.Count(),
                AverageExchangeRate = avgExchangeRate,
                CountriesWithoutCurrency = missingCurrency
            };

            return Ok(summary);
        }

        [HttpDelete("{name}")]
        public async Task<IActionResult> Delete(string name, CancellationToken cancellationToken)
        {
            await _countryService.DeleteCountryAsync(name, cancellationToken);
            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCountries(CancellationToken cancellationToken)
        {
            var all = await _countryRepository.GetAllAsync(cancellationToken);

            foreach (var c in all)
                await _countryRepository.DeleteAsync(c, cancellationToken);

            await _countryRepository.SaveChangesAsync(cancellationToken);

            return Ok("All countries deleted successfully.");
        }

    }
}
