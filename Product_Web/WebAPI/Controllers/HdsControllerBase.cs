using System;
using Libs.Helpers;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WebAPI.Controllers;

public abstract class HdsControllerBase : ControllerBase
{
    [NonAction]
    public override OkObjectResult Ok([ActionResultObjectValue] object? value)
        => new(ResponseUtil.Ok(value));

    [NonAction]
    protected CreatedResult Created([ActionResultObjectValue] object? value)
    {
        var uri = $"{Request.GetEncodedUrl()}/{value}";
        return new CreatedResult(uri, ResponseUtil.Created(value));
    }

    [NonAction]
    public override CreatedResult Created(string uri, [ActionResultObjectValue] object? value)
    {
        if (uri == null)
        {
            throw new ArgumentNullException(nameof(uri));
        }

        return new CreatedResult(uri, ResponseUtil.Created(value));
    }

    [NonAction]
    protected OkObjectResult Updated([ActionResultObjectValue] object? value)
        => base.Ok(ResponseUtil.Updated(value));


    [NonAction]
    protected OkObjectResult Deleted()
        => base.Ok(ResponseUtil.Deleted());
}