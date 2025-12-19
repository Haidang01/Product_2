// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseInDetail;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using Libraries.Models.SystemConfig;
// using Libs.Models.SystemConfig;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class PurchaseInDetailController : HdsControllerBase
//     {
//         private readonly PurchaseInDetailService _service;
//
//         public PurchaseInDetailController(ILogger logger, PurchaseInDetailService service)
//         {
//             _service = service;
//         }
//
//         ///// <summary>
//         ///// Tim kiem
//         ///// </summary>
//         ///// <param name="model"></param>
//         ///// <returns></returns>
//         //[HttpPost("search")]
//         //public async Task<ActionResult> Search([FromBody] Dictionary<string, string> model)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        StringHelper.TrimAllString(model);
//         //        res = await _service.GetData(model);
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
//         ///// Chi tiet
//         ///// </summary>
//         ///// <param name="itemId"></param>
//         ///// <returns></returns>
//         //[HttpGet("detail")]
//         //public async Task<ActionResult> Detail([FromQuery] int itemId)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.GetDataById(itemId);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//
//         //[HttpPost("upsert")]
//         //public async Task<ActionResult> Upsert([FromBody] PurchaseInDetailUpsertModel model)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        StringHelper.TrimAllString(model);
//         //        res = await _service.Upsert(model);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//
//         ///// <summary>
//         ///// Xoa
//         ///// </summary>
//         ///// <param name="itemId"></param>
//         ///// <returns></returns>
//         //[HttpGet("delete")]
//         //public async Task<ActionResult> Delete([FromQuery] int itemId)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.Delete(itemId);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//         [HttpPost("search")]
//         [HasPermission(Screens.PurchaseIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<dynamic>>>> GetSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize: pageSize, pageIndex: pageIndex);
//
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.PurchaseIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<PurchaseInDetailViewModel>>> GetModalData(int id)
//         {
//             var result = await _service.GetDataById(id);
//
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.PurchaseIn, Actions.Add, Actions.Edit)]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] PurchaseInDetailUpsertModel model)
//         //{
//         //    StringHelper.TrimAllString(model);
//         //    var result = await _service.Upsert(model);
//         //    return Ok(result);
//         //}
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//     }
// }