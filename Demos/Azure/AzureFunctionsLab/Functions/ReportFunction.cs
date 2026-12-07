using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzureFunctionsLab.Functions;

public class ReportFunction
{
    private readonly ILogger<ReportFunction> _logger;

    public ReportFunction(ILogger<ReportFunction> logger)
    {
        _logger = logger;
    }

    [Function("GenerateSalesReport")]
    public void Run(
        [TimerTrigger("%ReportSchedule%")]
        TimerInfo timer)
    {
        _logger.LogInformation(
            "Sales report generation started at {Time}",
            DateTime.UtcNow);

        int totalOrders = 150;
        decimal totalRevenue = 450000;
        int pendingOrders = 12;

        _logger.LogInformation(
            "Total Orders: {Orders}", totalOrders);

        _logger.LogInformation(
            "Total Revenue: {Revenue}", totalRevenue);

        _logger.LogInformation(
            "Pending Orders: {Pending}", pendingOrders);

        _logger.LogInformation(
            "Sales report generated successfully.");

        if (timer.ScheduleStatus != null)
        {
            _logger.LogInformation(
                "Next execution: {Next}",
                timer.ScheduleStatus.Next);
        }
    }
}