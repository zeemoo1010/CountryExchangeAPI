using CountryExchangeAPI.Services.ExternalServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CountryExchangeAPI.BackgroundServices
{
    public class CountryUpdateBackgroundService : BackgroundService
    {
        private readonly ILogger<CountryUpdateBackgroundService> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly TimeSpan _updateInterval = TimeSpan.FromHours(1);

        public CountryUpdateBackgroundService(
            ILogger<CountryUpdateBackgroundService> logger,
            IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🌍 Country background updater started.");

            await RefreshAndUpdateAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("⌛ Waiting {hours} hours before next update...", _updateInterval.TotalHours);
                await Task.Delay(_updateInterval, stoppingToken);

                await RefreshAndUpdateAsync(stoppingToken);
            }
        }

        private async Task RefreshAndUpdateAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();

                var refreshService = scope.ServiceProvider.GetRequiredService<ICountryRefreshService>();
                var exchangeRateService = scope.ServiceProvider.GetRequiredService<IExchangeRateService>();

                _logger.LogInformation("🔄 Refreshing countries...");
                await refreshService.RefreshCountriesAsync(cancellationToken);

                _logger.LogInformation("💱 Updating exchange rates...");
                await exchangeRateService.UpdateExchangeRatesAsync(cancellationToken);

                _logger.LogInformation("✅ Data update completed successfully!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error occurred while updating data.");
            }
        }
    }
}
