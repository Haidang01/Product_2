using System;
using HD_Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.MasterProcess;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MasterProcessController : HdsControllerBase
    {
        private readonly MasterProcessService _service;

        public MasterProcessController(MasterProcessService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterProcess, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<MasterProcessSearchDto>>>> GetSearchData(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //     return Ok(result);
        // }
        //
        // [HttpGet("{itemId:int}")]
        // [HasPermission(Screens.MasterProcess, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterProcessViewModel>>> GetModalData(Guid itemId)
        // {
        //     var result = await _service.GetDataById(itemId);
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [HasPermission(Screens.MasterError, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }
        //
        //
        // [HttpPut]
        // [HasPermission(Screens.MasterProcess, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterProcess, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterProcess, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //
        //     return Ok(result);
        // }
    }
}