using System.Globalization;
using System.Linq;
using Libs.Helpers;
using Libs.Resources;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using WebAPI.Middlewares;

namespace WebAPI.Configuration;

public static class AppConfig
{
    public static IApplicationBuilder ConfigMiddleware(this IApplicationBuilder app)
    {
        return app
                // .UseMiddleware(typeof(LicenseMiddleware))
                .UseMiddleware(typeof(GlobalExceptionMiddleware))
            ;
    }

    // Cấu hình CORS
    public static WebApplication ConfigCors(this WebApplication app)
    {
        app.UseCors(options =>
        {
            options
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(_ => true);
        });

        return app;
    }

    public static WebApplication ConfigLocalization<T>(this WebApplication app) where T : class, IBaseMessages
    {
        var supportedCultures = new[] { "en-US", "vi-VN", "ja-JP" };
        var localizationOptions = new RequestLocalizationOptions()
        {
            DefaultRequestCulture = new RequestCulture("en-US"),
            SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToArray(),
            SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToArray(),
            RequestCultureProviders = new IRequestCultureProvider[] { new AcceptLanguageHeaderRequestCultureProvider() }
        };

        app.UseRequestLocalization(localizationOptions);

        // Đảm bảo rằng IStringLocalizer<T> đã được đăng ký trong DI container
        var service = app.Services.GetService<IStringLocalizer<T>>()!;

        // Khởi tạo localization nếu cần
        LocalizationUtil.Init(service);

        return app;
    }
}