using CountryExchangeAPI.Context;
using CountryExchangeAPI.Entity;
using Microsoft.EntityFrameworkCore;

namespace CountryExchangeAPI.Repositories
{
    public class CountryRepository(ApplicationDbContext dbContext) : ICountryRepository
    {
        public async Task AddAsync(Country country, CancellationToken cancellationToken)
        {
            await dbContext.Countries.AddAsync(country, cancellationToken);
        }

        public async Task DeleteAsync(Country country, CancellationToken cancellationToken)
        {
            dbContext.Countries.Remove(country);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Countries.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Country?> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await dbContext.Countries
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower(), cancellationToken);

        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Countries.CountAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Country country, CancellationToken cancellationToken)
        {
            dbContext.Countries.Update(country);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task<IEnumerable<string?>> GetAllRegionsAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Countries
                .Select(c => c.Region)
                .Distinct()
                .ToListAsync(cancellationToken);
        }


        public async Task<decimal> GetAverageExchangeRateAsync(CancellationToken cancellationToken)
        {
            var countries = await dbContext.Countries
                .Where(c => c.ExchangeRate.HasValue && c.ExchangeRate > 0)
                .ToListAsync(cancellationToken);

            if (!countries.Any())
                return 0;

            return countries.Average(c => c.ExchangeRate!.Value);
        }



        public async Task<int> CountWithoutCurrencyAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Countries
                .CountAsync(c => string.IsNullOrEmpty(c.CurrencyCode), cancellationToken);
        }
    }
}
