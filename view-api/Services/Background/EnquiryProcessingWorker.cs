using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;
using StarlingHome.Api.Services.Enquiry;

namespace StarlingHome.Api.Services.Background;

public sealed class EnquiryProcessingWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EnquiryProcessingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var processor = scope.ServiceProvider.GetRequiredService<IEnquiryProcessor>();
                // && (e.RoomTypeInterest == null || e.BudgetRange == null))
                var enquiries = await db.Enquiries
                    .Where(e => e.Status == "New" )                      
                    .OrderBy(e => e.CreatedAt)
                    .Take(25)
                    .ToListAsync(stoppingToken);

                foreach (var enquiry in enquiries)
                {
                    await processor.ProcessAsync(enquiry, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process pending enquiries.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
