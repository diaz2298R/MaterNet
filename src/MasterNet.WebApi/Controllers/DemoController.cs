using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MasterNet.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        [HttpGet("nombre")]
        public string GetNombre()
        {
            return "Hello from MasterNet Web API!";
        }
    }
}
