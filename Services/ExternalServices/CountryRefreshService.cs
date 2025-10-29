using CountryExchangeAPI.Dto.External;
using CountryExchangeAPI.Entity;
using CountryExchangeAPI.Repositories;
using System.Net.Http;

namespace CountryExchangeAPI.Services.ExternalServices
{
    public class CountryRefreshService(ICountryRepository _countryRepository, HttpClient _httpClient) : ICountryRefreshService
    {
        public async Task RefreshCountriesAsync(CancellationToken cancellationToken)
        {
            var countries = await _httpClient.GetFromJsonAsync<List<CountryApiModel>>(
    "https://restcountries.com/v3.1/all?fields=name,capital,region,population,flags,currencies",
    cancellationToken);


            if (countries == null || countries.Count == 0)
                return;

            foreach (var apiCountry in countries)
            {
                var existing = await _countryRepository.GetByNameAsync(apiCountry.Name.Common, cancellationToken);
                if (existing != null)
                    continue;

                var newCountry = new Country
                {
                    Name = apiCountry.Name.Common,
                    Capital = apiCountry.Capital?.FirstOrDefault() ?? "N/A",
                    Region = apiCountry.Region,
                    Population = apiCountry.Population,
                    CurrencyCode = apiCountry.Currencies?.Keys.FirstOrDefault() ?? "N/A",
                    FlagUrl = apiCountry.Flags?.Png ?? apiCountry.Flags?.Svg ?? "N/A",
                    EstimatedGdp = 0,
                    ExchangeRate = 0,
                    LastRefreshedAt = DateTime.UtcNow
                };



                await _countryRepository.AddAsync(newCountry, cancellationToken);
            }

            await _countryRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
