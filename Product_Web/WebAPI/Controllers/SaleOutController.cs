// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Globalization;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.SaleOut;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
// using Libs.Models.SplitLabel;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class SaleOutController : HdsControllerBase
//     {
//         private readonly SaleOutService _service;
//
//         public SaleOutController(ILogger logger, SaleOutService service)
//         {
//             _service = service;
//         }
//
//         [HttpGet("GetListWarehouse")]
//         [HasPermission(Screens.SaleOut, Actions.View)]
//         public async Task<ActionResult<HdsResponse<SaleOutControlModel>>> GetListWH(string langCode, string controlCode)
//         {
//             var result = await _service.GetListWH(langCode, controlCode);
//
//             return Ok(result);
//         }
//
//         [HttpGet("GetListSO")]
//         [HasPermission(Screens.SaleOut, Actions.Add)]
//         public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetListPO(string fromDate, string toDate)
//         {
//             DateTime? fDate = null;
//             if (!string.IsNullOrEmpty(fromDate))
//             {
//                 var date = Convert.ToDateTime(fromDate, CultureInfo.InvariantCulture);
//                 fDate = new DateTime(date.Year, date.Month, date.Day, 00, 00, 00);
//             }
//
//             DateTime? tDate = null;
//             if (!string.IsNullOrEmpty(toDate))
//             {
//                 var date = Convert.ToDateTime(toDate, CultureInfo.InvariantCulture);
//                 tDate = new DateTime(date.Year, date.Month, date.Day, 23, 59, 59);
//             }
//
//             var result = await _service.GetListSO(fDate, tDate);
//             return Ok(result);
//         }
//
//         [HttpGet("GetListProduct")]
//         [HasPermission(Screens.SaleOut, Actions.Add)]
//         public async Task<ActionResult<HdsResponse<List<SaleOutUpsertModel>>>> GetListProductOutput(string so, string warehouseCode, string locationCode)
//         {
//             var res = await _service.GetListProductOutput(so, warehouseCode, locationCode);
//
//             return Ok(res);
//         }
//
//         [HttpPost("SaveProduct")]
//         [HasPermission(Screens.SaleOut, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> SaveProduct([FromBody] SaleOutSaveModel obj)
//         {
//             StringHelper.TrimAllString(obj);
//             var result = await _service.SaveProduct(obj.ListDataOutput, obj.User);
//             return Ok(result);
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.SaleOut, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<SaleOutViewDto>>>> GetProductOutputSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.SaleOut, Actions.View)]
//         public async Task<ActionResult<HdsResponse<SaleOutViewModel>>> GetProductOutputDetail(int Id)
//         {
//             var result = await _service.GetDataById(Id);
//             return Ok(result);
//         }
//
//         [HttpDelete("{id:int}")]
//         [HasPermission(Screens.SaleOut, Actions.View)]
//         public async Task<ActionResult<HdsResponse<string>>> Delete(int id)
//         {
//             await _service.Delete(id);
//             return Deleted();
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.SaleOut, Actions.Add, Actions.Edit)]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] SaleOutUpsertModel model)
//         //{
//         //    StringHelper.TrimAllString(model);
//         //    var result = await _service.Upsert(model);
//         //    return Ok(result);
//         //}
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject data)
//         {
//             StringHelper.TrimAllString(data);
//             var result = await _service.Upsert(data);
//             return Ok(result);
//         }
//
//         ///// <summary>
//         ///// Lấy đơn giá
//         ///// </summary>
//         ///// <param name="item"></param>
//         ///// <param name="cust"></param>
//         ///// <returns></returns>
//         //[HttpPost("unit-price")]
//         //public async Task<ActionResult> GetUnitPrice([FromBody] SaleOutUnitPriceModel req)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        StringHelper.TrimAllString(req);
//         //        res = await _service.GetUnitPrice(req);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//
//         [HttpPost("upload-data")]
//         [HasPermission(Screens.SaleOut, Actions.UploadData)]
//         public async Task<ActionResult<HdsResponse<int>>> UploadData([FromBody] string base64String)
//         {
//             var result = await _service.UploadData(base64String);
//             return Ok(result);
//         }
//
//         [HttpGet("download-template")]
//         [HasPermission(Screens.SaleOut, Actions.DownloadTemplate)]
//         public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
//         {
//             var result = await _service.DownloadTemplate();
//             return Ok(result);
//         }
//
//         [HttpGet("CheckQrScanned")]
//         public async Task<ActionResult<HdsResponse<bool>>> CheckQrScanned([FromQuery] string productCode, string qr)
//         {
//             var res = await _service.CheckQrScanned(productCode, qr);
//             return Ok(res);
//         }
//     }
// }