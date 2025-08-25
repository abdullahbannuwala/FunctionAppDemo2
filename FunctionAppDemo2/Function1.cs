using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionAppDemo2;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("HealthCheck3")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health3")] HttpRequest req)
    {
        _logger.LogInformation("Health check function proccessed a request");

        var response = new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow.ToString("o")
        };
        return new OkObjectResult(response);
    }









}