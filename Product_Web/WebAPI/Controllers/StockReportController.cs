// using HD_Helpers;
// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using WebAPI.Services;
// using System.Collections.Generic;
// using Libs.Models.StockReportInventory;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers;
//
// [Route("api/[controller]")]
// [ApiController]
// public class StockReportInventoryController : HdsControllerBase
// {
//     private readonly StockReportInventoryService _service;
//
//     public StockReportInventoryController(StockReportInventoryService service)
//     {
//         _service = service;
//     }
//
//     [HttpPost("search")]
//     [HasPermission(Screens.StockReportInventory, Actions.View)]
//     //public async Task<ActionResult<HdsResponse<List<StockReportInventoryViewDto>>>> GetInventoriesSearch(
//     //    [FromBody] Dictionary<string, string> model)
//     //{
//     //    StringHelper.TrimAllString(model);
//     //    var result = await _service.GetData(model);
//     //    return Ok(result);
//     //}
//     public async Task<ActionResult> GetProductSearch([FromQuery] int pageSize, [FromQuery] int pageIndex, [FromBody] Dictionary<string, string> searchCriteria)
//     {
//         StringHelper.TrimAllString(searchCriteria);
//         var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
//
//         return Ok(result);
//     }
//
//     [HttpGet("{id:int}")]
//     [HasPermission(Screens.StockReportInventory, Actions.View)]
//     public async Task<ActionResult<HdsResponse<List<StockReportInventoryDetailDto>>>> GetDetailStock(int id)
//     {
//         var result = await _service.GetDataDetailStock(id);
//         return Ok(result);
//     }
//     ///// <summary>
//     ///// Xoa
//     ///// </summary>
//     ///// <param name="itemId"></param>
//     ///// <returns></returns>
//     //[HttpGet("delete")]
//     //public async Task<ActionResult> DeleteInventories([FromQuery] int itemId)
//     //{
//     //    ServiceResponseModel res = new();
//     //    try
//     //    {
//     //        res = await _service.Delete(itemId);
//     //    }
//     //    catch (Exception ex)
//     //    {
//     //        _logger.LogError(ex.Message);
//     //        res.OnException(devMessage: ex.Message);
//     //    }
//     //    return Ok(res);
//     //}
// }