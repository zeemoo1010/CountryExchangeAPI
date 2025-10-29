using CountryExchangeAPI.Dto;
using CountryExchangeAPI.Entity;
using CountryExchangeAPI.Repositories;

namespace CountryExchangeAPI.Services
{
    public class CountryService(ICountryRepository _countryRepository) : ICountryService
    {

        public async Task<IEnumerable<CountryDto>> GetAllCountriesAsync(CancellationToken cancellationToken)
        {
            var countries = await _countryRepository.GetAllAsync(cancellationToken);

            return countries.Select(c => new CountryDto
            {
                Name = c.Name,
                Capital = c.Capital,
                Region = c.Region,
                Population = c.Population,
                CurrencyCode = c.CurrencyCode,
                ExchangeRate = c.ExchangeRate,
                EstimatedGdp = c.EstimatedGdp,
                FlagUrl = c.FlagUrl,
                LastRefreshedAt = c.LastRefreshedAt
            });
        }

        public async Task<CountryDto?> GetCountryByNameAsync(string name, CancellationToken cancellationToken)
        {
            var country = await _countryRepository.GetByNameAsync(name, cancellationToken);
            if (country == null) return null;

            return new CountryDto
            {
                Name = country.Name,
                Capital = country.Capital,
                Region = country.Region,
                Population = country.Population,
                CurrencyCode = country.CurrencyCode,
                ExchangeRate = country.ExchangeRate,
                EstimatedGdp = country.EstimatedGdp,
                FlagUrl = country.FlagUrl,
                LastRefreshedAt = country.LastRefreshedAt
            };
        }

        public async Task CreateCountryAsync(CreateCountryDto dto, CancellationToken cancellationToken)
        {
            var country = new Country
            {
                Name = dto.Name,
                Capital = dto.Capital,
                Region = dto.Region,
                Population = dto.Population,
                CurrencyCode = dto.CurrencyCode,
                ExchangeRate = dto.ExchangeRate,
                EstimatedGdp = (dto.Population * new Random().Next(1000, 2000)) / dto.ExchangeRate,
                FlagUrl = dto.FlagUrl,
                LastRefreshedAt = DateTime.UtcNow
            };

            await _countryRepository.AddAsync(country, cancellationToken);
            await _countryRepository.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteCountryAsync(string name, CancellationToken cancellationToken)
        {
            var country = await _countryRepository.GetByNameAsync(name, cancellationToken);
            if (country != null)
            {
                await _countryRepository.DeleteAsync(country, cancellationToken);
                await _countryRepository.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetTotalCountriesAsync(CancellationToken cancellationToken)
        {
            return await _countryRepository.GetTotalCountAsync(cancellationToken);
        }
    }
}
