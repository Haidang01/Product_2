// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.StockInventory;
// using HD_WebHelper;
// using WebAPI.Services;
// using System.Collections.Generic;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     [Authorize]
//     public class StockInventoryController : HdsControllerBase
//     {
//         private readonly StockInventoryService _service;
//
//         public StockInventoryController(ILogger logger, StockInventoryService service)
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
//         public async Task<ActionResult<HdsResponse<StockInventoryControlModel>>> GetListWH(string langCode, string controlCode)
//         {
//             var result = await _service.GetListWH(langCode, controlCode);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Luu thong tin kiem ke
//         /// </summary>
//         /// <param name="obj"></param>
//         /// <returns></returns>
//         [HttpPost("SaveInventory")]
//         public async Task<ActionResult<HdsResponse<int>>> SaveInventory([FromBody] StockInventoryUpsertModel obj)
//         {
//             StringHelper.TrimAllString(obj);
//             var result = await _service.SaveInventory(obj);
//
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Tim kiem
//         /// </summary>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         [HttpPost("search")]
//         public async Task<ActionResult<HdsResponse<List<StockInventoryViewDto>>>> GetInventorySearch(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpDelete("{id:int}")]
//         public async Task<ActionResult> DeleteInventory(int Id)
//         {
//             await _service.Delete(Id);
//             return Deleted();
//         }
//
//         [HttpGet("UpdateInventory")]
//         public async Task<ActionResult<HdsResponse<bool>>> UpdateInventory([FromQuery] DateTime inventoryDate)
//         {
//             var res = await _service.UpdateInventory(inventoryDate);
//             return Ok(res);
//         }
//
//         [HttpGet("{id:int}")]
//         public async Task<ActionResult<HdsResponse<StockInventoryViewModel>>> GetModalData([FromQuery] int id)
//         {
//             var res = await _service.GetModalData(id);
//             return Ok(res);
//         }
//     }
// }