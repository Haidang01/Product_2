using HD_Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Libs.Models.Commons;
using HD_WebHelper;
using WebAPI.Services;
using System.Collections.Generic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduceWithdrawalController : HdsControllerBase
    {
        private readonly ProduceWithdrawalService _service;

        public ProduceWithdrawalController(ILogger logger, ProduceWithdrawalService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.ProduceWithdrawal, Actions.View)]
        public async Task<ActionResult> GetWithdrawalMaterialSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.GetData(model, pageSize, pageIndex);
            return Ok(result);
        }
    }
}