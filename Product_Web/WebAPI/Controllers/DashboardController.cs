// using System.Threading.Tasks;
// using Libs.Models.Dashboard;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using WebAPI.Services;
//
// namespace WebAPI.Controllers;
// [Route("api/[controller]")]
// [ApiController]
// [Authorize]
// public class DashboardController : HdsControllerBase
// {
//     private readonly DashboardService _service;
//
//     public DashboardController(DashboardService service)
//     {
//         _service = service;
//     }
//
//     [HttpPost("search")]
//     public async Task<ActionResult> GetDashboardData(DashboardSearchDto searchDto)
//     {
//         return Ok(await _service.GetDashboardData(searchDto));
//     }
// }