using System;
using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Services;
using Libs.Models.MasterFactory;
using Libs.Models.Commons;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterFactoryController : HdsControllerBase
    {
        private readonly MasterFactoryService _service;

        public MasterFactoryController(MasterFactoryService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterFactory, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<FactorySearchDto>>>> GetDepartmentSearch(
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
        // [HasPermission(Screens.MasterFactory, Actions.View)]
        // public async Task<ActionResult> GetDetail([FromRoute] Guid id)
        // {
        //     var result = await _service.GetDataById(id);
        //
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [HasPermission(Screens.MasterProductType, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }
        //
        // [HttpPut]
        // [HasPermission(Screens.MasterFactory, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertDepartment([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterFactory, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterFactory, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
    }
}