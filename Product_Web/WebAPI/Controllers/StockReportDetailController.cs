// using HD_Helpers;
// using Libs.Models.Commons;
// using Libs.Models.StockReportDetail;
// using Microsoft.AspNetCore.Mvc;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using WebAPI.Configuration.Authorization.Attributes;
// using WebAPI.Services;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class StockReportDetailController : HdsControllerBase
//     {
//         private readonly StockReportDetailService _service;
//
//         public StockReportDetailController(StockReportDetailService service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.StockReportInventory, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<StockReportDetailViewDto>>>> GetInventoriesSearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//     }
// }