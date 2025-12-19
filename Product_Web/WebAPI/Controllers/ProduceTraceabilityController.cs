// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using WebAPI.Services;
// using System.Collections.Generic;
// using System.Linq;
//
// namespace WebAPI.Controllers;
//
// [Route("api/[controller]")]
// [ApiController]
// public class ProduceTraceabilityController : HdsControllerBase
// {
//     private readonly ProduceTraceabilityService _service;
//
//     public ProduceTraceabilityController(ProduceTraceabilityService service)
//     {
//         _service = service;
//     }
//
//     [HttpPost("search")]
//     public async Task<ActionResult<HdsResponse<PaginatedResult<dynamic>>>> GetDataSearch(
//         [FromQuery] int pageSize, [FromQuery] int pageIndex,
//         [FromBody] Dictionary<string, string> model)
//     {
//         var result = await _service.GetData(model, pageSize, pageIndex);
//         return Ok(result);
//     }
//
//     
//     [HttpGet("getProduceInDetail")]
//     public async Task<ActionResult<HdsResponse<dynamic>>> GetProduceDetail([FromQuery]  string branchCode, string soNo, string batchNo)
//     {
//         var result = await _service.GetProduceDetail(branchCode, soNo, batchNo);
//         return Ok(result);
//     }
//     
//     
//     //getPurchaseDetail
//     [HttpGet("getPurchaseInDetail")]
//     public async Task<ActionResult<HdsResponse<dynamic>>> GetPurchaseDetail([FromQuery] string branchCode, string soNo, string batchNo)
//     {
//         var result = await _service.GetPurchaseDetail(branchCode, soNo, batchNo);
//         return Ok(result);
//     }
// }