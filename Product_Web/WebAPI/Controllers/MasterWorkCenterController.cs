using System;
using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.MasterWorkCenter;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterWorkCenterController : HdsControllerBase
    {
        private readonly MasterWorkCenterService _service;

        public MasterWorkCenterController(MasterWorkCenterService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterWorkCenter, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<MasterWorkCenterSearchDto>>>> GetWcSearch(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:int}")]
        // [HasPermission(Screens.MasterWorkCenter, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterWorkCenterViewModel>>> GetWcDetail(Guid Id)
        // {
        //     var result = await _service.GetDataById(Id);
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
        // [HttpPut]
        // [HasPermission(Screens.MasterWorkCenter, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertWc([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterWorkCenter, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }

        [HttpGet("GetWarehouseCombobox")]
        [HasPermission(Screens.MasterWorkCenter, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetWarehouseCombobox(
            [FromQuery] string groupCode = "", string warehouseType = "")
        {
            var result = await _service.GetWarehouseCombobox(groupCode, warehouseType);
            return Ok(result);
        }

        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterWorkCenter, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }
    }
}