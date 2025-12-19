// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Globalization;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseReturn;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using Libs.Models.ProduceIn;
// using Libs.Models.PurchasePrice;
// using System.Dynamic;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class PurchaseReturnController : HdsControllerBase
//     {
//         private readonly PurchaseReturnService _service;
//
//         public PurchaseReturnController(ILogger logger, PurchaseReturnService service)
//         {
//             _service = service;
//         }
//
//         /// <summary>
//         /// Lay danh sach ngon ngu Control app va danh sach kho
//         /// </summary>
//         /// <param name="langCode"></param>
//         /// <param name="controlCode"></param>
//         /// <returns></returns>
//         [HttpGet("GetListWarehouse")]
//         public async Task<ActionResult> GetListWH([FromQuery] string langCode, string controlCode)
//         {
//             ServiceResponseModel res = new();
//             try
//             {
//                 res = await _service.GetListWH(langCode, controlCode);
//             }
//             catch (Exception ex)
//             {
//                 res.OnException(devMessage: ex.Message);
//             }
//             return Ok(res);
//         }
//
//         ///// <summary>
//         ///// Lay danh sach PO
//         ///// </summary>
//         ///// <param name="fromDate"></param>
//         ///// <param name="toDate"></param>
//         ///// <returns></returns>
//         [HttpGet("GetListPO")]
//         public async Task<ActionResult<HdsResponse<List<PurchaseReturnPoModel>>>> GetListPO([FromQuery] string fromDate, string toDate)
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
//             var result = await _service.GetListPO(fDate, tDate);
//             return Ok(result);
//         }
//
//         [HttpPost("SaveMaterial")]
//         public async Task<ActionResult<HdsResponse<int>>> SaveMaterial([FromBody] PurchaseReturnSaveModel obj)
//         {
//             StringHelper.TrimAllString(obj);
//             var res = await _service.SaveMaterial(obj.ListDataInput, obj.User);
//             return Ok(res);
//         }
//
//         [HttpPost("upsert")]
//         public async Task<ActionResult> Upsert([FromBody] PurchaseReturnUpsertModel model)
//         {
//             ServiceResponseModel res = new();
//             try
//             {
//                 StringHelper.TrimAllString(model);
//                 res = await _service.Upsert(model);
//             }
//             catch (Exception ex)
//             {
//                 res.OnException(devMessage: ex.Message);
//             }
//             return Ok(res);
//         }
//
//         /// <summary>
//         /// Tim kiem
//         /// </summary>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         [HttpPost("search")]
//         [HasPermission(Screens.PurchaseReturn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<PurchaseReturnViewDto>>>> GetMaterialSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.PurchaseReturn, Actions.View)]
//         public async Task<ActionResult> GetMaterialDetail(int Id)
//         {
//             var result = await _service.GetDataById(Id);
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.PurchaseReturn, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> UpsertData([FromBody] ExpandoObject model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//
//         [HttpDelete]
//         [HasPermission(Screens.PurchaseReturn, Actions.Delete)]
//         public async Task<ActionResult<string>> Delete([FromBody] List<string> ids)
//         {
//             await _service.Delete(ids);
//             return Deleted();
//         }
//
//         //[HttpPost("upload-data")]
//         //public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
//         //{
//         //    var result = await _service.UploadData(base64String);
//         //    return Ok(result);
//         //}
//
//         //[HttpGet("download-template")]
//         //[HasPermission(Screens.PurchaseReturn, Actions.DownloadTemplate)]
//         //public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
//         //{
//         //    var result = await _service.DownloadTemplate();
//         //    return Ok(result);
//         //}
//
//         [HttpGet("CheckQrScanned")]
//         public async Task<ActionResult<HdsResponse<bool>>> CheckQrScanned([FromQuery] string productCode, string purchasingStatus, string qr)
//         {
//             var res = await _service.CheckQrScanned(productCode, purchasingStatus, qr);
//             return Ok(res);
//         }
//
//         ///// <summary>
//         ///// Xoa
//         ///// </summary>
//         ///// <param name="itemId"></param>
//         ///// <returns></returns>
//         //[HttpGet("delete")]
//         //public async Task<ActionResult> DeleteMaterial([FromQuery] int itemId, string user)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.Delete(itemId, user);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//
//         ///// <summary>
//         ///// lấy danh sách nvl và ncc
//         ///// </summary>
//         ///// <param name="sono"></param>
//         ///// <returns></returns>
//         //[HttpGet("getlistmaterialvendor")]
//         //public async Task<ActionResult> GetListMaterialVendor(string pono)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.GetListMaterialVendor(pono);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//     }
// }