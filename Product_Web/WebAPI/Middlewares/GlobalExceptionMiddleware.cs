using System;
using System.Text.Json;
using System.Threading.Tasks;
using Libs.Constants;
using Libs.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using WebAPI.Exceptions;

namespace WebAPI.Middlewares;

public sealed class GlobalExceptionMiddleware : IMiddleware
{
    private static ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // Log chi tiết lỗi
        _logger.LogError(ex,
            "{Timestamp} - Unhandled exception occurred. Path: {Path}, Method: {Method}, ClientIP: {ClientIP}, Exception: {ExceptionType}, Message: {Message}, Inner Message: {InnerMessage}",
            DateTime.UtcNow,
            context.Request.Path,
            context.Request.Method,
            context.Connection.RemoteIpAddress?.ToString(),
            ex.GetType().Name,
            ex.Message, ex.InnerException?.Message);

        var errorCode = ex switch
        {
            HdsException hdsException => hdsException.Error,
            _ => ErrorMessages.InternalServerError
        };

        var response = ResponseUtil.Error(errorCode);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var result = JsonSerializer.Serialize(response, options);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = errorCode.Code;
        return context.Response.WriteAsync(result);
    }
}