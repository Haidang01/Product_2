using HD_Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.ProduceInstruction;
using HD_WebHelper;
using WebAPI.Services;
using System.Collections.Generic;
using Libs.Models.PurchaseOrder;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduceInstructionController : HdsControllerBase
    {
        private readonly CommonServices _commonServices;
        private readonly ProduceInstructionService _service;

        public ProduceInstructionController(ProduceInstructionService service, CommonServices commonServices)
        {
            _service = service;
            _commonServices = commonServices;
        }

        [HttpPost("search")]
        [HasPermission(Screens.ProduceInstruction, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<ProduceInstructionSearchModel>>>> GetIssueSlipSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.GetData(model, pageSize, pageIndex);
            return Ok(result);
        }
        
        [HttpGet("product-list-by-so")]
        public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetProductListBySo([FromQuery] string so)
        {
            var result = await _service.GetProductListBySo(so);
            return Ok(result);
        }
        
        
        

        [HttpPost("search-history")]
        [HasPermission(Screens.ProduceInstruction, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<ProduceInstructionHistoryViewDto>>>> Search(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.GetDataHistory1(model, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [HasPermission(Screens.ProduceInstruction, Actions.View)]
        public async Task<ActionResult<HdsResponse<ProduceInstructionViewModel>>> GetIssueSlipDetail(Guid Id)
        {
            var result = await _service.GetDataById1(Id);
            return Ok(result);
        }

        [HttpGet("branch-code-list")]
        [HasPermission(Screens.ProduceInstruction, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<List<ComboboxModel>>>> GetBranchCodeList([FromQuery] string So)
        {
            var result = await _service.GetListBranch(So);
            return Ok(result);
        }

        [HttpPut]
        [HasPermission(Screens.ProduceInstruction, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> UpsertIssueSlip([FromBody] ExpandoObject model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert1(model);
            return Ok(result);
        }

        [HttpPost("upload-data")]
        [HasPermission(Screens.ProduceInstruction, Actions.UploadData)]
        public async Task<ActionResult<HdsResponse<string>>> UploadData([FromBody] string base64String)
        {
            var result = await _service.UploadData1(base64String);
            return Ok(result);
        }

        [HttpGet("download-template")]
        [HasPermission(Screens.ProduceInstruction, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        {
            var result = await _service.DownloadTemplate();
            return Ok(result);
        }

        [HttpPost("export-data")]
        [HasPermission(Screens.ProduceInstruction, Actions.ExportData)]
        public async Task<ActionResult<HdsResponse<string>>> ExportData([FromBody] List<ProduceInstructionSearchModel> data)
        {
            var result = await _service.ExportData(data);
            return Ok(result);
        }

        [HttpGet("wo-code-list")]
        [HasPermission(Screens.ProduceInstruction, Actions.Print)]
        public async Task<ActionResult<HdsResponse<string>>> GetListWo()
        {
            var result = await _service.GetListWo();
            return Ok(result);
        }

        [HttpGet("print-data")]
        [HasPermission(Screens.ProduceInstruction, Actions.Print)]
        public async Task<ActionResult<HdsResponse<string>>> PrintData([FromQuery] string wo)
        {
            var result = await _service.PrintData(wo);
            return Ok(result);
        }
    }
}