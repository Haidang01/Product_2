using System;
using System.Threading.Tasks;
using HD_WebHelper;
using HD_WebHelper.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebAPI.Services;

namespace WebAPI.Controllers;

[Authorize]
public class WarehouseDiagramController : BaseApiController<WarehouseDiagramController>
{
    private readonly WarehouseDiagramServices _service;

    public WarehouseDiagramController(ILogger logger, WarehouseDiagramServices service) : base(logger)
    {
        _service = service;
    }


    [HttpGet("get-diagram")]
    public async Task<ActionResult> GetData([FromQuery] string warehouseCode)
    {
        var result = await _service.GetDiagram(warehouseCode);
        return Ok(result);
    }
    
    [HttpGet("get-slot-details")]
    public async Task<ActionResult> GetDetail([FromQuery] string id, string warehouse)
    {
        var result = await _service.GetDetail(id, warehouse);
        return Ok(result);
    }

   
}