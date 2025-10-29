using CountryExchangeAPI.Dto.External;
using CountryExchangeAPI.Repositories;

namespace CountryExchangeAPI.Services.ExternalServices
{
    public class ExchangeRateService(ICountryRepository _countryRepository, HttpClient  _httpClient) : IExchangeRateService
    {

        public async Task UpdateExchangeRatesAsync(CancellationToken cancellationToken)
        {
            // Get all countries from DB
            var countries = await _countryRepository.GetAllAsync(cancellationToken);

            if (!countries.Any())
                return;

            // Fetch exchange rates using USD as base
            var exchangeData = await _httpClient.GetFromJsonAsync<ExchangeApiModel>(
                "https://open.er-api.com/v6/latest/USD", cancellationToken);

            if (exchangeData?.Rates == null || exchangeData.Rates.Count == 0)
                return;

            foreach (var country in countries)
            {
                if (exchangeData.Rates.TryGetValue(country.CurrencyCode, out double rate))
                {
                    country.ExchangeRate = (decimal)rate;
                }
            }

            await _countryRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
