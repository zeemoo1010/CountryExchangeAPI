namespace CountryExchangeAPI.Services.ExternalServices
{
    public interface IExchangeRateService
    {
        Task UpdateExchangeRatesAsync(CancellationToken cancellationToken);
    }
}
