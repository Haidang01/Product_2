using Libs.Models.Commons;
using Libs.Models.MasterMachine;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;
using HD_Helpers;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemScreenController : HdsControllerBase
{
    private readonly SystemScreenServices _service;

    public SystemScreenController(SystemScreenServices service)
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


    [HttpGet("{id:guid}")]
    [HasPermission(Screens.SystemScreen, Actions.View)]
    public async Task<ActionResult> GetDetail([FromRoute] Guid id)
    {
        var result = await _service.GetDataById(id);

        return Ok(result);
    }

    [HttpDelete("delete")]
    [HasPermission(Screens.SystemScreen, Actions.Delete)]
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

    [HttpGet("GetDictionaryCodes")]
    public async Task<IActionResult> GetDictionaryCodes()
    {
        var result = await _service.GetDictionaryCode();
        return Ok(result);
    }

    [HttpPost("upload-data")]
    [HasPermission(Screens.MasterMachine, Actions.UploadData)]
    public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String, string uploadType)
    {
        var result = await _service.UploadData(base64String, uploadType);
        return Ok(result);
    }

    [HttpGet("download-template")]
    [HasPermission(Screens.SaleOrder, Actions.DownloadTemplate)]
    public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate(string uploadType)
    {
        var result = await _service.DownloadTemplate(uploadType);
        return Ok(result);
    }

    [HttpGet("update-detail")]
    public async Task<IActionResult> GetScreenConfiguration(string screenCode)
    {
        if (string.IsNullOrEmpty(screenCode))
            return BadRequest("ScreenCode is required.");

        var config = await _service.GetSystemScreenConfigAsync(screenCode);

        if (config == null)
            return NotFound();

        return Ok(config);
    }
}