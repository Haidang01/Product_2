using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.MasterMachine;
using Microsoft.AspNetCore.Mvc;
using System;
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
    public class SystemDictionaryController : HdsControllerBase
    {
        private readonly SystemDictionaryServices _service;

        public SystemDictionaryController(SystemDictionaryServices service)
        {
            _service = service;
        }
        [HttpPost("search")]
        [HasPermission(Screens.SystemDictionary, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<MachineSearchDto>>>> GetProductSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:Guid}")]
        [HasPermission(Screens.SystemDictionary, Actions.View)]
        public async Task<ActionResult> GetProducDetail(Guid id)
        {
            var result = await _service.GetDataById(id);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [HasPermission(Screens.MasterMachine, Actions.Delete)]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            await _service.Delete(id);
            return Deleted();
        }

        [HttpPut]
        [HasPermission(Screens.MasterMachine, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> UpsertProduct([FromBody] ExpandoObject model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert(model);
            return Ok(result);
        }

   
    }
}
