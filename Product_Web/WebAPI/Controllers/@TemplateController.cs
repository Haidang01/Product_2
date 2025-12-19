using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Libs.Models.Commons;
using WebAPI.Services;
using Libs.Models.Template;
using HD_Helpers;
using HD_WebHelper;

namespace WebAPI.Controllers
{
    [Authorize]
    //Controller
    public class TemplateController : BaseApiController<TemplateController>
    {
        private readonly MasterProduceTimeServices _service;

        //Controller Init
        public TemplateController(ILogger logger, MasterProduceTimeServices service) : base(logger)
        {
            _service = service;
        }

        [HttpPost("Search")]
        public async Task<ActionResult> GetData([FromBody] Dictionary<string, string> dictionaryData)
        {
            ServiceResponseModel res = new();
            try
            {
                //res = await _service.GetSearchData(dictionaryData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                res.OnException(devMessage: ex.Message);
            }
            return Ok(res);
        }

        [HttpGet("GetModalData")]
        public async Task<ActionResult> GetModalData([FromQuery] int id)
        {
            ServiceResponseModel res = new();
            try
            {
                //res = await _service.GetModalData(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                res.OnException(devMessage: ex.Message);
            }
            return Ok(res);
        }

        [HttpPost("Upsert")]
        public async Task<ActionResult> Upsert([FromBody] TemplateUpsertModel model)
        {
            ServiceResponseModel res = new();
            try
            {
                StringHelper.TrimAllString(model);
                //res = await _service.Upsert(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                res.OnException(devMessage: ex.Message);
            }
            return Ok(res);
        }

        [HttpGet("Delete")]
        public async Task<ActionResult> Delete([FromQuery] int id)
        {
            ServiceResponseModel res = new();
            try
            {
                //res = await _service.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                res.OnException(devMessage: ex.Message);
            }
            return Ok(res);
        }

    }
}
