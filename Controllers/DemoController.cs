using College_App.MyLogging;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace College_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors(PolicyName = "AllowOnlyGoogle")]
    public class DemoController : Controller
    {

        private readonly ILogger<DemoController> _myLogger;

        public DemoController(ILogger<DemoController> myLogger)
        {
            _myLogger = myLogger;

        }

        
            
           [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult Index()
        {
            _myLogger.LogTrace("Trace: Traced Started");
            _myLogger.LogError("Error: Error Started");
            _myLogger.LogInformation("Information: Information Started");
            _myLogger.LogCritical("Critical: Critical Started");
            _myLogger.LogWarning("Warning: Log Warning Started");
            return Ok();
        }
    }
}