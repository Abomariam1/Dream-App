using Microsoft.Extensions.Logging;

namespace ZamzamUiCompact.Services;

/// <summary>
/// Managed host of the application.
/// </summary>
public class ApplicationHostService(IServiceProvider serviceProvider,
    ILogger<ApplicationHostService> logger): IHostedService
{


    /// <summary>
    /// Triggered when the application host is ready to start the service.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the start process has been aborted.</param>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("start application");
        await HandleActivationAsync();
    }

    /// <summary>
    /// Triggered when the application host is performing a graceful shutdown.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the shutdown process should no longer be graceful.</param>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Application Closed");
        await Task.CompletedTask;
    }

    /// <summary>
    /// Creates main window during activation.
    /// </summary>
    private async Task HandleActivationAsync()
    {
        StartUpWindows window = (StartUpWindows)serviceProvider.GetRequiredService(typeof(StartUpWindows));
        window.Show();
        logger.LogInformation("Starting ZamzamFilter Program - {date}", DateTime.Now);
        await Task.CompletedTask;
    }

}
