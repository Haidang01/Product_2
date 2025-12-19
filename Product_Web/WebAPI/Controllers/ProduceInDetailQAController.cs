// using HD_Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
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
//     public class ProduceInDetailQaController : HdsControllerBase
//     {
//         private readonly ProduceInDetailQaService _service;
//
//         public ProduceInDetailQaController(ProduceInDetailQaService service)
//         {
//             _service = service;
//         }
//
//
//         [HttpPost("search")]
//         [HasPermission(Screens.ProduceIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<ProduceInDetailViewDto>>>> Search(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.ProduceIn, Actions.View)]
//         public async Task<ActionResult<HdsResponse<ProduceInDetailViewModel>>> Detail([FromRoute] int id)
//         {
//             var result = await _service.GetDataById(id);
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
//     }
// }