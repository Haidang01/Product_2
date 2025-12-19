// using System;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseOrder;
// using WebAPI.Services;
// using System.Collections.Generic;
// using System.Dynamic;
// using Libs.Models.ProduceIn;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using Libs.Models.SaleOrder;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class PurchaseOrderController : HdsControllerBase
//     {
//         private readonly CommonServices _commonServices;
//         private readonly PurchaseOrderService _service;
//
//         public PurchaseOrderController(ILogger logger, PurchaseOrderService service, CommonServices commonServices)
//         {
//             _service = service;
//             _commonServices = commonServices;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.PurchaseOrder, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<PurchaseOrderSearchDto>>>> GetPoSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//         [HttpGet("GetDataPrintPallet")]
//         public async Task<ActionResult> GetDataPrintPallet(DateTime orderDate, string poNo)
//         {
//             var result = await _service.GetDataPrintPallet(orderDate, poNo);
//             
//             return Ok(result);
//         }
//         
//         [HttpGet("get-list-po-by-order-date")]
//         public async Task<ActionResult> GetListPoByOrderDate(DateTime orderDate)
//         {
//             var result = await _service.GetListPoByOrderDate(orderDate);
//             
//             return Ok(result);
//         }
//
//         [HttpPost("search-order-history")]
//         [HasPermission(Screens.PurchaseOrder, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<OrderHistoryViewDto>>>> SearchHistory(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             var result = await _service.GetOrderHistory(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Chi tiet
//         /// </summary>
//         /// <param name="itemId"></param>
//         /// <returns></returns>
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.PurchaseOrder, Actions.View)]
//         public async Task<ActionResult> GetPoDetail(int id)
//         {
//             var result = await _service.GetDataById(id);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Xoa
//         /// </summary>
//         /// <param name="itemId"></param>
//         /// <returns></returns>
//         [HttpDelete("{id:int}")]
//         [HasPermission(Screens.PurchaseOrder, Actions.Delete)]
//         public async Task<ActionResult<HdsResponse<string>>> DeletePo(int Id)
//         {
//             await _service.Delete(Id);
//             return Deleted();
//         }
//
//         /// <summary>
//         /// Insert or Update
//         /// </summary>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         //[HttpPut]
//         //public async Task<ActionResult<HdsResponse<int>>> UpsertPo([FromBody] PurchaseOrderUpsertModel model)
//         //{
//         //    StringHelper.TrimAllString(model);
//         //    var result = await _service.Upsert(model);
//         //    return Ok(result);
//         //}
//
//         [HttpPut]
//         [HasPermission(Screens.PurchaseOrder, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> UpsertPo([FromBody] ExpandoObject model)
//         {
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Lấy danh sách chi nhánh Sale Order
//         /// </summary>
//         /// <param name="sono"></param>
//         /// <returns></returns>
//         [HttpGet("list-branch")]
//         [HasPermission(Screens.PurchaseOrder, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetListBranch(string sono)
//         {
//             var result = await _service.GetListBranch(sono);
//             return Ok(result);
//         }
//
//
//         [HttpGet("list-po")]
//         [HasPermission(Screens.PurchaseOrder, Actions.Print)]
//         public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetListPO()
//         {
//             var result = await _service.GetListPO();
//             return Ok(result);
//         }
//
//         ///// <summary>
//         ///// Lấy đơn giá
//         ///// </summary>
//         ///// <param name="item"></param>
//         ///// <param name="vendor"></param>
//         ///// <returns></returns>
//         //[HttpPost("unit-price")]
//         //public async Task<ActionResult> GetUnitPrice([FromBody] PurchaseOrderUnitPriceModel req)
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
//         [HttpGet("print")]
//         [HasPermission(Screens.PurchaseOrder, Actions.Print)]
//         public async Task<ActionResult<HdsResponse<string>>> PrintData(string poNo)
//         {
//             var result = await _service.PrintData(poNo);
//             return Ok(result);
//         }
//         
//         [HttpGet("list-product-material-combobox")]
//         public async Task<ActionResult<HdsResponse<string>>> GetListProductMaterialCombobox([FromQuery] string soNo, string brandCode)
//         {
//             var result = await _service.GetListProductMaterialCombobox(soNo, brandCode);
//             return Ok(result);
//         }
//
//         [HttpPost("upload-data")]
//         [HasPermission(Screens.PurchaseOrder, Actions.UploadData)]
//         public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
//         {
//             var res = await _service.UploadData(base64String);
//             return Ok(res);
//         }
//
//         [HttpGet("download-template")]
//         [HasPermission(Screens.PurchaseOrder, Actions.DownloadTemplate)]
//         public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
//         {
//             var result = await _service.DownloadTemplate();
//             return Ok(result);
//         }
//
//         [HttpPost("export-data")]
//         [HasPermission(Screens.PurchaseOrder, Actions.ExportData)]
//         public async Task<ActionResult> ExportData([FromBody] List<PurchaseOrderSearchDto> data)
//         {
//             var result = await _service.ExportData(data);
//             return Ok(result);
//         }
//
//         [HttpPost("unit-price")]
//         [HasPermission(Screens.PurchaseOrder, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<string>>> GetUnitPrice([FromBody] PurchaseOrderUnitPriceModel req)
//         {
//             var result = await _service.GetUnitPrice(req);
//             return Ok(result);
//         }
//         
//         [HttpPost("PrintLabel")]
//         public async Task<ActionResult<string>> PrintLabel([FromBody] List<PalletLabelPrintItem>  dataPrint)
//         {
//             var res = await _service.GeneratePdf(dataPrint);
//             return Ok(res);
//         }
//     }
// }