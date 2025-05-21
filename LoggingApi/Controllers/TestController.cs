namespace LoggingApi.Controllers;

using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{ 
    private readonly ILogger<TestController> _logger;

    public TestController(ILogger<TestController> logger)
    {
        _logger = logger;
    }
    [HttpPost("test-logger")]
    public IActionResult TestLogger()
    {
        _logger.LogInformation("The log is working!");
        _logger.LogWarning("The log is a warning");
        _logger.LogError("The log is not working"); 
        
        return Ok("Logs gerados com sucesso!");
    }
}