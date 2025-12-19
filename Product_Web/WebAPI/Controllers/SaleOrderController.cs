using System;
using HD_Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.SaleOrder;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleOrderController : HdsControllerBase
    {
        private readonly SaleOrderService _service;

        public SaleOrderController(SaleOrderService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.SaleOrder, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<SaleOrderSearchDto>>>> GetSoSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:Guid}")]
        [HasPermission(Screens.SaleOrder, Actions.View)]
        public async Task<ActionResult> GetSoDetail(Guid id)
        {
            var result = await _service.GetDataById(id);
            return Ok(result);
        }

        [HttpGet("reloadProduct")]
        [HasPermission(Screens.SaleOrder, Actions.View)]
        public async Task<ActionResult<HdsResponse<string>>> ProductByProductCode([FromQuery] string productCode)
        {
            var result = await _service.ProductByProductCode(productCode);
            return Ok(result);
        }

        [HttpDelete("delete")]
        [HasPermission(Screens.SaleOrder, Actions.Delete)]
        public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)

        {
            await _service.Delete(ids);
            return Deleted();
        }

        [HttpPut]
        [HasPermission(Screens.SaleOrder, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> UpsertSo([FromBody] ExpandoObject model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert(model);
            return Ok(result);
        }

        [HttpPost("unit-price")]
        [HasPermission(Screens.SaleOrder, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<string>>> GetUnitPrice([FromBody] SaleOrderUnitPriceModel req)
        {
            StringHelper.TrimAllString(req);
            var result = await _service.GetUnitPrice(req);
            return Ok(result);
        }

        [HttpPost("upload-data")]
        [HasPermission(Screens.SaleOrder, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<string>>> UploadData([FromBody] string base64String)
        {
            var result = await _service.UploadData(base64String);
            return Ok(result);
        }

        [HttpPost("upload-data-update")]
        [HasPermission(Screens.SaleOrder, Actions.UploadData)]
        public async Task<ActionResult<HdsResponse<string>>> UploadDataUpdate([FromBody] string base64String)
        {
            var result = await _service.UploadData(base64String);
            return Ok(result);
        }

        [HttpGet("download-template")]
        [HasPermission(Screens.SaleOrder, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        {
            var result = await _service.DownloadTemplate();
            return Ok(result);
        }

        [HttpPost("export-data")]
        [HasPermission(Screens.SaleOrder, Actions.ExportData)]
        public async Task<ActionResult<HdsResponse<string>>> ExportData([FromBody] List<SaleOrderSearchDto> data)
        {
            var result = await _service.ExportData(data);
            return Ok(result);
        }
    }
}