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
    public class SystemMenuController : HdsControllerBase
    {
        private readonly SystemMenuServices _service;

        public SystemMenuController(SystemMenuServices service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.MasterMachine, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<MachineSearchDto>>>> GetProductSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:Guid}")]
        [HasPermission(Screens.MasterMachine, Actions.View)]
        public async Task<ActionResult> GetProducDetail(Guid id)
        {
            var result = await _service.GetDataById(id);
            return Ok(result);
        }

        [HttpDelete]
        [HasPermission(Screens.UserAccount, Actions.Delete)]
        public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)

        {
            await _service.Delete(ids);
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

        [HttpGet("download-template")]
        [HasPermission(Screens.MasterPurchasePrice, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        {
            var result = await _service.DownloadTemplate();
            return Ok(result);
        }

        [HttpPost("upload-data")]
        public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        {
            var result = await _service.UploadData(base64String);
            return Ok(result);
        }
    }
}