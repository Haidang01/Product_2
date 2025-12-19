using System;
using HD_Helpers;
using Libraries.Models.UserConfig;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserConfigController : HdsControllerBase
    {
        private readonly UserConfigServices _service;

        public UserConfigController(ILogger logger, UserConfigServices service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.UserConfig, Actions.View)]
        public async Task<ActionResult> GetSearch( [FromQuery] int pageSize, [FromQuery] int pageIndex, [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [HasPermission(Screens.UserAccount, Actions.View)]
        public async Task<ActionResult> GetDetail([FromRoute] Guid id)
        {
            var result = await _service.GetDataById(id);

            return Ok(result);
        }

        [HttpPut]
        [HasPermission(Screens.UserConfig, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert(model);
            return Ok(result);
        }

    }
}