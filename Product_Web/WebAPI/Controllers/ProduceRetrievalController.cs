using HD_Helpers;
using HD_WebHelper;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    public class ProduceRetrievalController : BaseApiController<ProduceRetrievalController>
    {
        private readonly ProduceRetrievalServices _service;

        public ProduceRetrievalController(ILogger logger, ProduceRetrievalServices service) : base(logger)
        {
            _service = service;
        }
        
        [HttpPost("search")]
        [HasPermission(Screens.ProduceRetrieval, Actions.View)]
        public async Task<ActionResult> Search([FromBody] Dictionary<string, string> model)
        {
            ServiceResponseModel res = new();
            try
            {
                StringHelper.TrimAllString(model);
                res = await _service.GetData(model);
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