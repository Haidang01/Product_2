// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Libs.Models.ProduceTransferDetail;
// using WebAPI.Services;
// using HD_WebHelper;
// using Libs.Models.Commons;
// using WebAPI.Configuration.Authorization.Attributes;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ProduceTransferDetailController : HdsControllerBase
//     {
//         private readonly ProduceTransferDetailServices _service;
//
//         public ProduceTransferDetailController(ILogger logger, ProduceTransferDetailServices service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.ProduceTransfer, Actions.View)]
//         public async Task<ActionResult> GetSearchData(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.ProduceTransfer, Actions.View)]
//         public async Task<ActionResult<HdsResponse<ProduceTranserDetailViewModel>>> GetModalData(int id)
//         {
//             var result = await _service.GetModalData(id);
//             return Ok(result);
//         }
//
//         [HttpPut]
//         [HasPermission(Screens.ProduceTransfer, Actions.Add, Actions.Edit)]
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ProduceTranserDetailUpsertModel model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//     }
// }