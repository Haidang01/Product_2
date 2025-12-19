using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using HD_Helpers;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using Libs.Models.MasterMold;
using Libs.Models.SystemTranslate;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemTranslateController : HdsControllerBase
{
    private readonly SystemTranslateService _service;

    public SystemTranslateController(SystemTranslateService service)
    {
        _service = service;
    }

    [HttpPost("search")]
    [HasPermission(Screens.SystemTranslate, Actions.View)]
    public async Task<ActionResult<HdsResponse<List<SystemTranslateSearchDto>>>> GetDataSearch(
        [FromQuery] int pageSize, [FromQuery] int pageIndex,
        [FromBody] Dictionary<string, string> searchCriteria)
    {
        StringHelper.TrimAllString(searchCriteria);
        var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Screens.UserGroup, Actions.View)]
    public async Task<ActionResult> GetDetail([FromRoute] Guid id)
    {
        var result = await _service.GetDataById(id);

        return Ok(result);
    }

    [HttpDelete]
    [HasPermission(Screens.MasterError, Actions.Delete)]
    public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<Guid> ids)
    {
        await _service.Delete(ids);
        return Deleted();
    }


    [HttpPut]
    [HasPermission(Screens.SystemTranslate, Actions.Add, Actions.Edit)]
    public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
    {
        StringHelper.TrimAllString(model);
        var result = await _service.Upsert(model);
        return Updated(result);
    }

    [HttpPost("upload-data")]
    [HasPermission(Screens.SystemTranslate, Actions.UploadData)]
    public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
    {
        var result = await _service.UploadData(base64String);
        return Ok(result);
    }

    [HttpGet("download-template")]
    [HasPermission(Screens.SystemTranslate, Actions.DownloadTemplate)]
    public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
    {
        var result = await _service.DownloadTemplate();
        return Ok(result);
    }
}