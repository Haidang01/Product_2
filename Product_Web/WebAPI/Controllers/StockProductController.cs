// using Libs.Models.ProduceIn;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using Newtonsoft.Json.Linq;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using WebAPI.Services;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class StockProductController : HdsControllerBase
//     {
//         private readonly StockProductService _service;
//         public StockProductController(ILogger logger, StockProductService service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("GetBatchNoCombobox")]
//         public async Task<ActionResult> GetBatchNoCombobox([FromQuery] string wo, string productCode)
//         {
//             var result = await _service.GetBatchNoCombobox(wo, productCode);
//             return Ok(result);
//         }
//
//         [HttpPost("SaveProduct")]
//         public async Task<ActionResult> SaveProduct([FromBody] JObject request)
//         {
//             var pallets = request["ListDataInput"]?.ToObject<List<PalletLabelPrintItem>>();
//
//             var result = await _service.SaveProduct(pallets);
//             return Ok(result);
//         }
//     }
// }
