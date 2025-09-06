using Library.Application.Abstractions.Services;
using Library.Application.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Configuration = Library.Application.Configuration;

namespace Library.Application.Services;

public class OverdueProcessingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Configuration.LibrarySettings _librarySettings;
    private readonly ILogger<OverdueProcessingService> _logger;

    public OverdueProcessingService(
        IServiceProvider serviceProvider,
        IOptions<Configuration.LibrarySettings> librarySettings,
        ILogger<OverdueProcessingService> logger)
    {
        _serviceProvider = serviceProvider;
        _librarySettings = librarySettings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_librarySettings.AutoProcessOverdue)
        {
            _logger.LogInformation("Overdue processing is disabled in settings");
            return;
        }

        _logger.LogInformation("Overdue processing service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOverdueTransactionsAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromMinutes(_librarySettings.OverdueProcessingIntervalMinutes), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing overdue transactions");
                // Wait a bit before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Overdue processing service stopped");
    }

    private async Task ProcessOverdueTransactionsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var transactionService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

        _logger.LogInformation("Processing overdue transactions...");

        await transactionService.ProcessOverdueTransactionsAsync(cancellationToken);

        _logger.LogInformation("Overdue transactions processing completed");
    }
}
