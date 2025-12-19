using System;
using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.MasterLocation;
using Microsoft.AspNetCore.Mvc;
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
    public class MasterLocationController : HdsControllerBase
    {
        private readonly MasterLocationService _service;

        public MasterLocationController(MasterLocationService service)
        {
            _service = service;
        }
        // [HttpPost("search")]
        // [HasPermission(Screens.MasterLocation, Actions.View)]
        // public async Task<ActionResult> GetLocationSearch(
        //    [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //    [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id}")]
        // [HasPermission(Screens.MasterLocation, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterLocationViewModel>>> GetLocationDetail(Guid id)
        // {
        //     var result = await _service.GetDataById(id);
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
        // [HasPermission(Screens.MasterLocation, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var res = await _service.Upsert(model);
        //     return Ok(res);
        // }
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterLocation, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var res = await _service.UploadData(base64String);
        //     return Ok(res);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterLocation, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var res = await _service.DownloadTemplate();
        //     return Ok(res);
        // }

        [HttpGet("GetLocationCombobox")]
        [HasPermission(Screens.MasterWorkCenter, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetWarehouseCombobox(
            [FromQuery] string warehouseCode = "")
        {
            var result = await _service.GetLocationCombobox(warehouseCode);
            return Ok(result);
        }
    }
}