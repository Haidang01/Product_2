using System;
using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Services;
using Libs.Models.Commons;
using System.Dynamic;
using Libs.Models.MasterFactory;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterProductGroupController : HdsControllerBase
    {
        private readonly MasterProductGroupService _service;

        public MasterProductGroupController(MasterProductGroupService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterProductGroup, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<FactorySearchDto>>>> Search(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:guid}")]
        // [HasPermission(Screens.MasterProductGroup, Actions.View)]
        // public async Task<ActionResult> GetDetail([FromRoute] Guid id)
        // {
        //     var result = await _service.GetDataById(id);
        //
        //     return Ok(result);
        // }

        // [HttpDelete]
        // [HasPermission(Screens.MasterProductGroup, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }

        // [HttpPut]
        // [HasPermission(Screens.MasterProductGroup, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertData([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }

        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterProductGroup, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterDepartment, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var res = await _service.DownloadTemplate();
        //     return Ok(res);
        // }
    }
}