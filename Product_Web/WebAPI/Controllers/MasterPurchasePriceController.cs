using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.MasterFactory;
using Libs.Models.PurchasePrice;
using Libs.Models.PurchasePrice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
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
    public class MasterPurchasePriceController : HdsControllerBase
    {
        private readonly MasterPurchasePriceService _service;

        public MasterPurchasePriceController(MasterPurchasePriceService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // public async Task<ActionResult<HdsResponse<List<FactorySearchDto>>>> Search(
        //    [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //    [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:guid}")]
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
        // [HasPermission(Screens.MasterPurchasePrice, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertData([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterPurchasePrice, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }
    }
}