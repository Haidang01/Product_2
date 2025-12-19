using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Libs.Models.MasterCustomerVendor;
using Libs.Models.Commons;
using HD_Helpers;
using static Libs.Constants.ConstantSystemPermission;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterCustomerVendorController : HdsControllerBase
    {
        private readonly MasterCustomerVendorService _service;

        public MasterCustomerVendorController(ILogger logger, MasterCustomerVendorService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.View)]
        // public async Task<ActionResult<HdsResponse<List<MasterCustomerVendorSearchDto>>>> GetDataSearch(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:Guid}")]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterCustomerVendorModel>>> GetBomDetail(Guid id)
        // {
        //     var result = await _service.GetDataById(id);
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }
        //
        // [HttpPut]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertBom([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterCustomerVendor, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }

        [HttpGet("GetCustomerVendorCombobox")]
        [HasPermission(Screens.MasterCustomerVendor, Actions.Add)]
        public async Task<ActionResult> GetCustomerVendorCombobox(string groupCode)
        {
            var result = await _service.GetCustomerVendorCombobox(groupCode);
            return Ok(result);
        }
    }
}