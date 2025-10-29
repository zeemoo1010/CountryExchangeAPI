using CountryExchangeAPI.Dto;

namespace CountryExchangeAPI.Services
{
    public interface ICountryService
    {
        Task<IEnumerable<CountryDto>> GetAllCountriesAsync(CancellationToken cancellationToken);
        Task<CountryDto?> GetCountryByNameAsync(string name, CancellationToken cancellationToken);
        Task CreateCountryAsync(CreateCountryDto dto, CancellationToken cancellationToken);
        Task DeleteCountryAsync(string name, CancellationToken cancellationToken);
        Task<int> GetTotalCountriesAsync(CancellationToken cancellationToken);
    }
}
