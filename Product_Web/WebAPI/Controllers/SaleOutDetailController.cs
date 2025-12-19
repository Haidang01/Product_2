// using HD_Helpers;
// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.SaleOutDetail;
// using WebAPI.Services;
// using System.Collections.Generic;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class SaleOutDetailController : HdsControllerBase
//     {
//         private readonly SaleOutDetailService _service;
//
//         public SaleOutDetailController(SaleOutDetailService service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.SaleOut, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<SaleOutDetailModelDto>>>> Search(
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
//         public async Task<ActionResult> Detail(int Id)
//         {
//             var result = await _service.GetDataById(Id);
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.SaleOut, Actions.Add, Actions.Edit)]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] SaleOutDetailUpsertModel model)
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