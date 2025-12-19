// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Globalization;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.StockTransfer;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     [Authorize]
//     public class StockTransferController : HdsControllerBase
//     {
//         private readonly StockTransferService _service;
//
//         public StockTransferController(ILogger logger, StockTransferService service)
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
//         public async Task<ActionResult<HdsResponse<StockTransferControlModel>>> GetListWH(string langCode, string controlCode)
//         {
//             var result = await _service.GetListWH(langCode, controlCode);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Lay danh sach chi thi chuyen
//         /// </summary>
//         /// <param name="fromDate"></param>
//         /// <param name="toDate"></param>
//         /// <param name="fromWarehouse"></param>
//         /// <param name="toWarehouse"></param>
//         /// <returns></returns>
//         [HttpGet("GetListDelivery")]
//         public async Task<ActionResult<HdsResponse<List<StockTransferUpsertModel>>>> GetListDelivery(string fromDate, string toDate, string fromWarehouse, string toWarehouse)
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
//             var result = await _service.GetListDelivery(fDate, tDate, fromWarehouse, toWarehouse);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Luu thong tin chuyen kho 
//         /// </summary>
//         /// <param name="obj"></param>
//         /// <returns></returns>
//         [HttpPost("SaveWarehouseTransfer")]
//         public async Task<ActionResult> SaveWarehouseTransfer([FromBody] StockTransferSaveModel obj)
//         {
//             StringHelper.TrimAllString(obj);
//             var result = await _service.SaveWarehouseTransfer(obj.ListDataChange, obj.User);
//             return Ok(result);
//         }
//         [HttpPost("search")]
//         public async Task<ActionResult<HdsResponse<StockTransferViewDto>>> GetWarehouseTransferSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         public async Task<ActionResult<HdsResponse<StockTransferViewModel>>> GetWarehouseTransferDetail(int Id)
//         {
//             var res = await _service.GetDataById(Id);
//             return Ok(res);
//         }
//
//         [HttpDelete("{id:int}")]
//         public async Task<ActionResult<HdsResponse<string>>> DeleteWarehouseTransfer(int Id)
//         {
//             await _service.Delete(Id);
//             return Deleted();
//         }
//
//         [HttpPut]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] StockTransferUpsertModel model)
//         //{
//         //    StringHelper.TrimAllString(model);
//         //    var result = await _service.Upsert(model);
//         //    return Ok(result);
//         //}
//         public async Task<ActionResult<HdsResponse<int>>> UpsertData([FromBody] ExpandoObject model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//
//         [HttpPost("upload-data")]
//         public async Task<ActionResult<HdsResponse<int>>> UploadData([FromBody] string base64String)
//         {
//             var result = await _service.UploadData(base64String);
//             return Ok(result);
//         }
//
//         [HttpGet("download-template")]
//         public async Task<ActionResult> DownloadTemplate()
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