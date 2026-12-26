namespace MachineToMachine.Job;

public class OrdersClient(HttpClient http)
{
    public Task<string> GetCountAsync(CancellationToken cancellationToken) => http.GetStringAsync("/orders/count", cancellationToken);
}

// 7- The program without a user: it runs every 10 seconds and calls the API.
public class ReportJob(OrdersClient orders, ILogger<ReportJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        do
        {
            try
            {
                logger.LogInformation("Report: {Answer}", await orders.GetCountAsync(stoppingToken));
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning("The API did not answer: {Message}", ex.Message);
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
