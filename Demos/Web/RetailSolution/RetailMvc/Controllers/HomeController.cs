using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RetailMvc.Models;

namespace RetailMvc.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IConfiguration configuration, ILogger<HomeController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public IActionResult Index()
    {
        _logger.LogInformation(
            "Retail application home page accessed");

        ViewBag.StoreName =
            _configuration["RetailSettings:StoreName"];

        ViewBag.Version =
            _configuration["RetailSettings:Version"];

        ViewBag.EnvironmentName =
            _configuration["RetailSettings:EnvironmentName"];

        ViewBag.WelcomeMessage =
            _configuration["RetailSettings:WelcomeMessage"];

        ViewBag.InstanceId =
            Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID")
            ?? Environment.MachineName;
        ViewBag.DbConnectionString = _configuration.GetConnectionString("RetailDbConnection");

        ViewBag.ServerTime = DateTime.UtcNow;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Status()
    {
        _logger.LogInformation("Status endpoint accessed");

        return Json(new
        {
            Application = "RetailWebApp",
            Version = _configuration["RetailSettings:Version"],
            Environment =
                _configuration["RetailSettings:EnvironmentName"],
            InstanceId =
                Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID")
                ?? Environment.MachineName,
            Status = "Running",
            Timestamp = DateTime.UtcNow
        });
    }

    [HttpGet]
    public IActionResult TestLog()
    {
        _logger.LogInformation("Test information message");
        _logger.LogWarning("Test warning message");
        _logger.LogError("Simulated application error");

        return Content("Test log messages generated.");
    }

    [HttpGet]
    public IActionResult TestError()
    {
        throw new InvalidOperationException(
            "Simulated application exception");
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId =
                Activity.Current?.Id ??
                HttpContext.TraceIdentifier
        });
    }
}
