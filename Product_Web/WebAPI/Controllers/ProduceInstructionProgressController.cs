using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.ProduceInstructionProgress;
using Libs.Models.ProduceInDetail;
using Libs.Models.StockReportInventory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduceInstructionProgressController : HdsControllerBase
    {
        private readonly ProduceInstructionProgressService _service;

        public ProduceInstructionProgressController(ILogger logger, ProduceInstructionProgressService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.ProduceInstructionProgress, Actions.View)]
        public async Task<ActionResult> GetProductSearch([FromQuery] int pageSize, [FromQuery] int pageIndex, [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);

            return Ok(result);
        }

        [HttpGet("produce-in/{soNo}")]
        [HasPermission(Screens.ProduceInstructionProgress, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<StockReportInventoryDetailDto>>>> GetDetail(string soNo)
        {
            var result = await _service.GetDataDetail(soNo);
            return Ok(result);
        }
        
        [HttpGet("produce-in-detail/{soNo}")]
        [HasPermission(Screens.ProduceInstructionProgress, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<StockReportInventoryDetailDto>>>> GetDataDetailProduceIn(string soNo)
        {
            var result = await _service.GetDataDetailProduceIn(soNo);
            return Ok(result);
        }
    }
}
