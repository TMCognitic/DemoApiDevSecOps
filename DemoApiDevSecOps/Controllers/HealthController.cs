using Microsoft.AspNetCore.Mvc;

namespace DemoApiDevSecOps.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "OK" });
        }
    }
}
