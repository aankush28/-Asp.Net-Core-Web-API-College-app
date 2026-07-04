using DemoNeoGovTest.MyLogging;
using Microsoft.AspNetCore.Mvc;

namespace DemoNeoGovTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly ILogger<DemoController> _Logger;
        public DemoController(ILogger<DemoController> myLogger)
        {
            _Logger = myLogger;
        }
        [HttpGet]
        [ProducesResponseType(200)]
        public ActionResult Index() {
            _Logger.LogTrace("Log message from trace method");
            _Logger.LogDebug("Log message from LogDebug method");
            _Logger.LogInformation("Log message from LogInformation method");
            _Logger.LogWarning("Log message from LogWarning method");
            _Logger.LogError("Log message from LogError method");
            _Logger.LogCritical("Log message from LogCritical method");

            return Ok("Logged successfully");
        }

    }
}
