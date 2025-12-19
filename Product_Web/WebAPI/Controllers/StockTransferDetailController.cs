using System;
using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.StockTransferDetail;
using WebAPI.Services;
using System.Collections.Generic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTransferDetailController : HdsControllerBase
    {
        private readonly StockTransferDetailService _service;

        public StockTransferDetailController(ILogger logger, StockTransferDetailService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.StockTransfer, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<StockTransferDetailViewDto>>>> Search(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.GetData(model, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [HasPermission(Screens.StockTransfer, Actions.View)]
        public async Task<ActionResult<HdsResponse<StockTransferDetailViewModel>>> Detail(Guid Id)
        {
            var result = await _service.GetDataById(Id);
            return Ok(result);
        }

        [HttpPut]
        [HasPermission(Screens.StockTransfer, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] StockTransferDetailUpsertModel model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert(model);
            return Ok(result);
        }
    }
}