using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemControlController : HdsControllerBase
    {
        private readonly SystemControlService _service;

        public SystemControlController(SystemControlService service)
        {
            _service = service;
        }

        [HttpGet("GetControl")]
        public async Task<ActionResult> GetControl([FromQuery] string screenCode)
        {
            var result = await _service.GetControl(screenCode);
            return Ok(result);
        }
    }
}