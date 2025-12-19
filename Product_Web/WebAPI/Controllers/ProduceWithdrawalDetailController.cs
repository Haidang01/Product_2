// using HD_Helpers;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.StockWithdrawal;
// using WebAPI.Services;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
// using System.Dynamic;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class StockWithdrawalController : HdsControllerBase
//     {
//         private readonly StockWithdrawalService _service;
//
//         public StockWithdrawalController(ILogger logger, StockWithdrawalService service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.StockWithdrawal, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<StockWithdrawalSearchDto>>>> GetWithdrawalMaterialSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.StockWithdrawal, Actions.View)]
//         public async Task<ActionResult<HdsResponse<StockWithdrawalViewModel>>> GetManufacturingDetail(int Id)
//         {
//             var result = await _service.GetManufacturingDetail(Id);
//             return Ok(result);
//         }
//
//         [HttpGet("GetBom")]
//         [HasPermission(Screens.StockWithdrawal, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<object>>> GetBom(string productCode, string wo)
//         {
//             var result = await _service.GetBom(wo, productCode);
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.StockWithdrawal, Actions.Add, Actions.Edit)]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] List<StockWithdrawalUpsertModel> data)
//         //{
//         //    var res = await _service.Upsert(data);
//         //    return Ok(res);
//         //}
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//         
//         [HttpGet("product-options-by-wo")]
//         public async Task<ActionResult> GetProductOptionsByWo([FromQuery] string wo)
//         {
//             var result = await _service.GetProductOptionsByWo(wo);
//             return Ok(result);
//         }
//     }
// }