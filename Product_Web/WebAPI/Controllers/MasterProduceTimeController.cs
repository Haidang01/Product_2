using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.MasterProduceTime;
using WebAPI.Services;
using HD_Helpers;
using static Libs.Constants.ConstantSystemPermission;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MasterProduceTimeController : HdsControllerBase
    {
        private readonly MasterProduceTimeServices _service;

        public MasterProduceTimeController(MasterProduceTimeServices service)
        {
            _service = service;
        }


        // [HttpPost("search")]
        // [HasPermission(Screens.MasterProduceTime, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<MasterProduceTimeSearchDto>>>> GetData(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:int}")]
        // [HasPermission(Screens.MasterProduceTime, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterProduceTimeViewModel>>> GetModalData(Guid id)
        // {
        //     var result = await _service.GetModalData(id);
        //     return Ok(result);
        // }
        //
        // [HttpPut]
        // [HasPermission(Screens.MasterProduceTime, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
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
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterProduceTime, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterProduceTime, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }
    }
}