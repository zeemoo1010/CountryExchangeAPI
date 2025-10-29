namespace CountryExchangeAPI.Services.ExternalServices
{
    public interface ICountryRefreshService
    {
        Task RefreshCountriesAsync(CancellationToken cancellationToken);
    }
}
