using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using WebAPI.Configuration;
using WebAPI.Resources;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFile("Logs/LogSystem-{Date}.txt");

var configuration = builder.Configuration;

builder.Services.AddDbContext(configuration)
    .AddCacheConfig()
    .AddLoggingConfig()
    .AddMemoryCache()
    .AddDependencyInjectionService()
    .AddLocalizationConfig()
    .AddMiddlewareConfig()
    .AddPermissionAuthorization()
    .AddAuthorizationConfig(configuration)
    .AddSwaggerDocumentation()
    .AddResponseCompressionConfig()
    .AddCorsService()
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    })
    .AddNewtonsoftJson();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebAPI v1"));
}

app.ConfigCors()
    .ConfigLocalization<LocalizaMessages>()
    .UseHttpsRedirection()
    .UseResponseCompression()
    .UseRouting()
    .ConfigMiddleware()
    .UseAuthentication()
    .UseAuthorization()
    .UseEndpoints(endpoints => { endpoints.MapControllers(); });
app.Run();