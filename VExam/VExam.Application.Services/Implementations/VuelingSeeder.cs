using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VExam.Application.Contracts;
using VExam.Domain.Entities;
using VExam.XCutting;

public class VuelingSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<VuelingSeeder> _logger;
    private static bool _hasRun = false;

    public VuelingSeeder(IServiceProvider serviceProvider, ILogger<VuelingSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (_hasRun) return;
        _hasRun = true;

        using var scope = _serviceProvider.CreateScope();
        var vuelingService = scope.ServiceProvider.GetRequiredService<IVuelingService>();

        _logger.LogInformation("Starting VuelingSeeder...");

        var seedResult = await vuelingService.SeedAllAsync(cancellationToken);

        if (seedResult.HasErrors)
        {
            _logger.LogError("VuelingSeeder failed: {Errors}", string.Join(", ", seedResult.Errors.Select(e => e.Message)));
        }
        else
        {
            _logger.LogInformation("VuelingSeeder completed successfully.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
