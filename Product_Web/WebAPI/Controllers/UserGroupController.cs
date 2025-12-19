using System;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Services;
using Libs.Models.SystemPermission;
using Libs.Models.UserGroup;
using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.UserAccount;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserGroupController : HdsControllerBase
{
    private readonly UserGroupServices _service;

    public UserGroupController(UserGroupServices service)
    {
        _service = service;
    }

    [HttpPost("search")]
    [HasPermission(Screens.UserGroup, Actions.View)]
    public async Task<ActionResult> Search( [FromQuery] int pageSize, [FromQuery] int pageIndex, [FromBody] Dictionary<string, string> searchCriteria)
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

    [HttpPut]
    [HasPermission(Screens.UserGroup, Actions.Add, Actions.Edit)]
    public async Task<ActionResult<HdsResponse<int>>> UpsertGroup([FromBody] ExpandoObject model)
    {
        StringHelper.TrimAllString(model);
        var result = await _service.Upsert(model);
        return Ok(result);
    }

    [HttpPost("upload-data")]
    public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
    {
        var result = await _service.UploadData(base64String);
        return Ok(result);
    }

    [HttpGet("modal-permission")]
    [HasPermission(Screens.UserGroup, Actions.View)]
    public async Task<ActionResult> ModalPermission([FromQuery] Guid id)
    {
        var res = await _service.GetModalPermission(id);
        return Ok(res);
    }


    [HttpPost("update-permission")]
    [HasPermission(Screens.UserGroup, Actions.Add , Actions.Edit)]
    public async Task<ActionResult> UpsertPermission([FromBody] List<SystemPermissionUpsertModel> model)
    {
        return Ok(await _service.UpsertPermission(model));
    }

    [HttpGet("download-template")]
    [HasPermission(Screens.UserGroup, Actions.DownloadTemplate)]
    public async Task<ActionResult> DownloadTemplate()
    {
        var res = await _service.DownloadTemplate();
        return Ok(res);
    }


    [HttpDelete]
    [HasPermission(Screens.MasterError, Actions.Delete)]
    public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<Guid> ids)
    {
        await _service.Delete(ids);
        return Deleted();
    }

}