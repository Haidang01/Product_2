// using Libs.Models.ProduceIn;
// using Libs.Models.SplitLabel;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using Newtonsoft.Json.Linq;
// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using WebAPI.Services;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class SplitLabelController : HdsControllerBase
//     {
//         private readonly SplitLabelService _service;
//
//         public SplitLabelController(ILogger logger, SplitLabelService service)
//         {
//             _service = service;
//         }
//
//         //[HttpGet("GetListPalletHistory")]
//         //public async Task<ActionResult> GetListPalletHistory([FromQuery] string palletNo)
//         //{
//         //    var result = await _service.GetListPalletHistory(palletNo);
//         //    return Ok(result.Data);
//         //}
//
//         [HttpPost("SaveSplitLabel")]
//         public async Task<ActionResult> SaveSplitLabel([FromBody] JObject request)
//         {
//             string typeLabel = request["typeLabel"]?.ToString();
//             //string palletOld = request["palletOld"]?.ToString();
//             var palletLabelPrintDataModel = request["listDataPrint"]?.ToObject<List<PalletLabelPrintItem>>();
//
//             var result = await _service.SaveSplitLabel(typeLabel, palletLabelPrintDataModel);
//             return Ok(result);
//         }
//     }
// }
