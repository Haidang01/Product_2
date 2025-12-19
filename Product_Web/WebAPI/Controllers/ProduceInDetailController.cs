// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.ProduceInDetail;
// using WebAPI.Services;
// using HD_WebHelper;
// using System.Collections.Generic;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ProduceInDetailController : HdsControllerBase
//     {
//         private readonly ProduceInDetailService _service;
//
//         public ProduceInDetailController(ILogger logger, ProduceInDetailService service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.ProduceIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<ProduceInDetailViewDto>>>> Search(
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
//         public async Task<ActionResult<HdsResponse<ProduceInDetailViewModel>>> Detail(int Id)
//         {
//             var result = await _service.GetDataById(Id);
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.ProduceIn, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ProduceInDetailUpsertModel model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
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
//     }
// }