// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using Newtonsoft.Json;
// using Newtonsoft.Json.Linq;
// using System;
// using System.Globalization;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.ProduceIn;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
// //using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ProduceInController : HdsControllerBase
//     {
//         private readonly ProduceInService _service;
//
//         public ProduceInController(ILogger logger, ProduceInService service)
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
//         public async Task<ActionResult<HdsResponse<ProduceInControlModel>>> GetListWH(string langCode, string controlCode)
//         {
//             var result = await _service.GetListWH(langCode, controlCode);
//             
//             return Ok(result);
//         }
//         
//         
//         [HttpGet("GetDataPrintPallet")]
//         public async Task<ActionResult<HdsResponse<ProduceInControlModel>>> GetDataPrintPallet(DateTime produceDate)
//         {
//             var result = await _service.GetDataPrintPallet(produceDate);
//             
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Lay danh sach WO
//         /// </summary>
//         /// <param name="fromDate"></param>
//         /// <param name="toDate"></param>
//         /// <returns></returns>
//         [HttpGet("GetListWO")]
//         public async Task<ActionResult<HdsResponse<List<ProduceInWoModel>>>> GetListWO(string fromDate, string toDate)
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
//             var result = await _service.GetListWO2(fDate, tDate);
//
//
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Luu thong tin san xuat
//         /// </summary>
//         /// <param name="obj"></param>
//         /// <returns></returns>
//         [HttpPost("SaveLine")]
//         public async Task<ActionResult<HdsResponse<int>>> SaveLine([FromBody] ProduceInSaveModel obj)
//         {
//             StringHelper.TrimAllString(obj);
//             var result = await _service.SaveLine(obj.ListDataInput, obj.User);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Check so luong thuc theo BOM
//         /// </summary>
//         /// <param name="obj"></param>
//         /// <returns></returns>
//         [HttpPost("CheckQuantity")]
//         public async Task<ActionResult<HdsResponse<decimal>>> CheckQuantity([FromBody] JObject obj)
//         {
//             string user = obj["User"]?.ToString();
//             var input = JsonConvert.DeserializeObject<ProduceInWoModel>(obj["DataInput"].ToString());
//
//             var result = await _service.CheckQuantity(input, user);
//             return Ok(result);
//         }
//
//
//         [HttpPost("search")]
//         [HasPermission(Screens.ProduceIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<ProduceInViewDto>>>> GetMaterialSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize: pageSize, pageIndex: pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.ProduceIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<ProduceInViewModel>>> GetMaterialDetail(int Id)
//         {
//             var result = await _service.GetDataById(Id);
//             return Ok(result);
//         }
//
//         [HttpDelete("{id:int}")]
//         [HasPermission(Screens.ProduceIn, Actions.Delete)]
//         public async Task<ActionResult<HdsResponse<string>>> DeleteMaterial(int Id)
//         {
//             await _service.Delete(Id);
//             return Deleted();
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.ProduceIn, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject data)
//         {
//             StringHelper.TrimAllString(data);
//             var result = await _service.Upsert(data);
//             return Ok(result);
//         }
//
//         ///// <summary>
//         ///// lấy danh sách sp
//         ///// </summary>
//         ///// <param name="sono"></param>
//         ///// <returns></returns>
//         //[HttpGet("getlistitem")]
//         //public async Task<ActionResult> GetListItem(string wo)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.GetListItem(wo);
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
//         [HasPermission(Screens.ProduceIn, Actions.UploadData)]
//         public async Task<ActionResult> UploadData([FromBody] string base64String)
//         {
//             var res = await _service.UploadData(base64String);
//             return Ok(res);
//         }
//
//         [HttpGet("download-template")]
//         [HasPermission(Screens.ProduceIn, Actions.DownloadTemplate)]
//         public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
//         {
//             var result = await _service.DownloadTemplate();
//             return Ok(result);
//         }
//
//         [HttpGet("status-list")]
//         [HasPermission(Screens.ProduceIn, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetStatusList([FromQuery] string type)
//         {
//             var result = await _service.GetListStatus(type);
//             return Ok(result);
//         }
//
//         [HttpGet("CheckQrScanned")]
//         public async Task<ActionResult<HdsResponse<bool>>> CheckQrScanned([FromQuery] string productCode, string produceInStatus, string qr)
//         {
//             var res = await _service.CheckQrScanned(productCode, produceInStatus, qr);
//             return Ok(res);
//         }
//         
//         
//         [HttpPost("PrintLabel")]
//         public async Task<ActionResult<string>> PrintLabel([FromBody] List<PalletLabelPrintItem>  dataPrint)
//         {
//             var res = await _service.GeneratePdf(dataPrint);
//             return Ok(res);
//         }
//     }
// }