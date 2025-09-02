using Microsoft.AspNetCore.Mvc;

namespace Api_Key_Auth.Controllers
{
    public class TestHeadersController : Controller
    {
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var clientId = HttpContext.Request.Headers["X-CLIENT-ID"];
            var requestId = HttpContext.Request.Headers["X-REQUEST-ID"];

            return Ok(new
            {
                message = "TestHeaders Service is running",
                client = clientId.ToString(),
                requestId = requestId.ToString()
            });
        }
    }
}
