using System.Threading.Tasks;
using HD_WebHelper.Models;
using Microsoft.AspNetCore.Http;
using WebAPI.Services;

namespace WebAPI.Middlewares;

public class LicenseMiddleware
{
    private readonly RequestDelegate _next;
    private readonly LicenseService _licenseService;

    public LicenseMiddleware(RequestDelegate next, LicenseService licenseService)
    {
        _next = next;
        _licenseService = licenseService;
    }

    public async Task Invoke(HttpContext context)
    {
        var isLicensed = await _licenseService.ValidateServer();
        if (!isLicensed)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden; 
            var errorResponse = new ServiceResponseModel
            {
                Message = "License",
                ResponseCode = StatusCodes.Status403Forbidden
            };
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(errorResponse);
            return;
        }
        await _next(context);
    }
}