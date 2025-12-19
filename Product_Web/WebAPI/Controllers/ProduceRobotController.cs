// using HD_Helpers;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Threading.Tasks;
// using Libs.Models.ProduceRobot;
// using WebAPI.Services;
// using HD_WebHelper;
// using Libs.Models.Commons;
// using static Libs.Constants.ConstantSystemPermission;
//
// namespace WebAPI.Controllers
// {
//     public class ProduceRobotController : BaseApiController<ProduceRobotController>
//     {
//         private readonly ProduceRobotServices _service;
//
//         public ProduceRobotController(ILogger logger, ProduceRobotServices service) : base(logger)
//         {
//             _service = service;
//         }
//
//         [HttpPost("Connect")]
//         public async Task<ActionResult> Connect([FromBody] ProduceRobotConnectModel obj)
//         {
//             ServiceResponseModel res = new();
//             try
//             {
//                 StringHelper.TrimAllString(obj);
//                 res = await _service.Connect(obj);
//             }
//             catch (Exception ex)
//             {
//                 res.OnException(message: ex.Message);
//             }
//
//             return Ok(res);
//         }
//
//         [HttpPost("SaveResult")]
//         public async Task<ActionResult> SaveResult([FromBody] ProduceRobotResultModel obj)
//         {
//             ServiceResponseModel res = new();
//             try
//             {
//                 StringHelper.TrimAllString(obj);
//                 res = await _service.SaveResult(obj);
//             }
//             catch (Exception ex)
//             {
//                 res.OnException(message: ex.Message);
//             }
//
//             return Ok(res);
//         }
//     }
// }