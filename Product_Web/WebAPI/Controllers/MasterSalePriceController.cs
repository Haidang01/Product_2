using System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.MasterSalePrice;
using Libs.Models.Commons;
using HD_Helpers;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterSalePriceController : HdsControllerBase
    {
        private readonly MasterSalePriceService _service;

        public MasterSalePriceController(MasterSalePriceService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // public async Task<ActionResult<HdsResponse<MasterSalePriceSearchDto>>> GetData(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.GetData(model, pageSize, pageIndex);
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
        // [HasPermission(Screens.UserAccount, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        //
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }
        //
        // [HttpPut]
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
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }

        [HttpGet("reloadProduct")]
        [HasPermission(Screens.MasterSalePrice, Actions.View)]
        public async Task<ActionResult<HdsResponse<string>>> ProductByProductCode([FromQuery] string productCode)
        {
            var result = await _service.ProductByProductCode(productCode);
            return Ok(result);
        }
    }
}