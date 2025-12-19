using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.HistorySaleOrder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Libs.Constants.ConstantSystemPermission;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorySaleOrderController : HdsControllerBase
    {
        private readonly HistorySaleOrderService _service;

        public HistorySaleOrderController(ILogger logger, HistorySaleOrderService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.SaleOrder, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<HistorySaleOrderViewDto>>>> GetInventoriesSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.GetData(model, pageSize, pageIndex);
            return Ok(result);
        }
    }
}