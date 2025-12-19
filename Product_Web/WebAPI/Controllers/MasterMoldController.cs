using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.MasterMold;
using Libs.Models.Commons;
using HD_Helpers;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using static Libs.Constants.ConstantSystemPermission;
using WebAPI.Configuration.Authorization.Attributes;
using System.Linq;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MasterMoldController : HdsControllerBase
{
    private readonly MasterMoldService _service;

    public MasterMoldController(MasterMoldService service)
    {
        _service = service;
    }

    // [HttpPost("search")]
    // [HasPermission(Screens.MasterMold, Actions.View)]
    // public async Task<ActionResult<HdsResponse<PaginatedResult<dynamic>>>> GetDataSearch(
    //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
    //     [FromBody] Dictionary<string, string> model)
    // {
    //     var result = await _service.GetData(model, pageSize, pageIndex);
    //     return Ok(result);
    // }
    //
    // [HttpGet("{id:guid}")]
    // [HasPermission(Screens.MasterMold, Actions.View)]
    // public async Task<ActionResult> GetDetail([FromRoute] Guid id)
    // {
    //     var result = await _service.GetDataById(id);
    //
    //     return Ok(result);
    // }


    // [HttpDelete]
    // [HasPermission(Screens.MasterMold, Actions.Delete)]
    // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
    //
    // {
    //     await _service.Delete(ids);
    //     return Deleted();
    // }
    //
    // [HttpPut]
    // [HasPermission(Screens.MasterMold, Actions.Add, Actions.Edit)]
    // public async Task<ActionResult<HdsResponse<int>>> UpsertData([FromBody] ExpandoObject model)
    // {
    //     StringHelper.TrimAllString(model);
    //     var result = await _service.Upsert(model);
    //     return Ok(result);
    // }


    // [HttpPost("upload-data")]
    // [HasPermission(Screens.MasterMold, Actions.UploadData)]
    // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
    // {
    //     var result = await _service.UploadData(base64String);
    //     return Ok(result);
    // }
    //
    // [HttpGet("download-template")]
    // [HasPermission(Screens.MasterMold, Actions.DownloadTemplate)]
    // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
    // {
    //     var result = await _service.DownloadTemplate();
    //     return Ok(result);
    // }
}