using CountryExchangeAPI.Entity;

namespace CountryExchangeAPI.Repositories
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken);
        Task<Country?> GetByNameAsync(string name, CancellationToken cancellationToken);
        Task AddAsync(Country country, CancellationToken cancellationToken);
        Task UpdateAsync(Country country, CancellationToken cancellationToken);
        Task DeleteAsync(Country country, CancellationToken cancellationToken);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<IEnumerable<string?>> GetAllRegionsAsync(CancellationToken cancellationToken);
        Task<decimal> GetAverageExchangeRateAsync(CancellationToken cancellationToken);
        Task<int> CountWithoutCurrencyAsync(CancellationToken cancellationToken);
    }
}
