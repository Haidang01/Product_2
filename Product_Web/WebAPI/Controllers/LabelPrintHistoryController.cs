using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using WebAPI.Services;
using System.Collections.Generic;
using Libs.Models.PalletPrintHistory;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LabelPrintHistoryController : HdsControllerBase
{
    private readonly LabelPrintHistoryService _service;

    public LabelPrintHistoryController(LabelPrintHistoryService service)
    {
        _service = service;
    }

    [HttpPost("search")]
    [HasPermission(Screens.LabelPrintHistory, Actions.View)]
    public async Task<ActionResult> GetProductSearch([FromQuery] int pageSize, [FromQuery] int pageIndex, [FromBody] Dictionary<string, string> searchCriteria)
    {
        StringHelper.TrimAllString(searchCriteria);
        var result = await _service.GetData(searchCriteria, pageSize, pageIndex);

        return Ok(result);
    }

    //[HttpGet("GetDetail")]
    // [HasPermission(Screens.PalletPrintHistory, Actions.View)]
    //public async Task<ActionResult<HdsResponse<List<dynamic>>>> GetDetail([FromQuery] string woNo, [FromQuery] string palletNo)
    //{
    //    var result = await _service.GetDetail(woNo, palletNo);
    //    return Ok(result);
    //}
   
}