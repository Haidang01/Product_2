using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using WebApplication.Helpers;
using Microsoft.AspNetCore.ResponseCompression;
using HD_WebHelper;
using static Libs.Constants.WebApp;
using static HD_WebHelper.Constant;
using System;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Mvc.Razor;
using System.Resources;
using Microsoft.Extensions.Logging;

namespace WebApplication
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            WEB_API_URL = Configuration["ServiceUrl"];
            //Add service logger
            services.AddTransient(provider =>
            {
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                const string categoryName = "Any";
                return loggerFactory.CreateLogger(categoryName);
            });

            string secretKey = HD_Helpers.StringHelper.GenerateRandomString(32);

            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddHttpClient<BaseWebAppServices>();

            services.AddScoped<BaseWebAppServices>();
            services.AddScoped<LanguageHelper>();

            //Authentication Middleware
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromHours(COOKIE_EXPIRED_HOURS);
                options.LoginPath = LOGIN_PATH;
            });

            services.AddAuthentication(PROJECT_NAME).AddCookie(PROJECT_NAME, options =>
            {
                options.AccessDeniedPath = new PathString(LOGIN_PATH);
                options.ExpireTimeSpan = TimeSpan.FromHours(COOKIE_EXPIRED_HOURS);
                options.Cookie = new CookieBuilder
                {
                    //Domain = "",
                    HttpOnly = true,
                    Name = "token",
                    Path = "/",
                    SameSite = SameSiteMode.Lax,
                    SecurePolicy = CookieSecurePolicy.SameAsRequest
                };
                options.Events = new CookieAuthenticationEvents
                {
                    OnSignedIn = context =>
                    {
                        return Task.CompletedTask;
                    },
                    OnSigningOut = context =>
                    {
                        return Task.CompletedTask;
                    },
                    OnValidatePrincipal = context =>
                    {
                        return Task.CompletedTask;
                    }
                };
                options.LoginPath = new PathString(LOGIN_PATH);
                options.ReturnUrlParameter = "RequestPath";
                options.SlidingExpiration = true;
            });

            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationFormats.Add("{0}.cshtml");
            });

            services.AddControllersWithViews();

            //Configuration multiple languages
            services.AddLocalization(options => options.ResourcesPath = "Resources");
            services.AddMvc()
                           .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                           .AddDataAnnotationsLocalization();
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var cultures = new List<CultureInfo> {
                       new CultureInfo("en-US"),
                       new CultureInfo("ja-JP"),
                       new CultureInfo("vi-VN")
                 };

                options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("vi-VN");
                options.SupportedCultures = cultures;
                options.SupportedUICultures = cultures;
            });

            HD_WebComponents.Helpers.LanguageHelper.ResourceScreen = new("WebApplication.Resources.Views.Shared.Screens.Screens", typeof(Resources.Views.Shared.Screens.Screens).Assembly);
            HD_WebComponents.Helpers.LanguageHelper.ResourceShared = new("WebApplication.Resources.Views.Shared.MyShared.MyShared", typeof(Resources.Views.Shared.MyShared.MyShared).Assembly);

            services.Configure<KestrelServerOptions>(options =>
            {
                options.Limits.MaxRequestBodySize = 104857600; // 100MB
            });

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(COOKIE_EXPIRED_HOURS);
                options.Cookie.HttpOnly = true;
            });
            services.AddControllersWithViews();
            services.AddRazorPages();

            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRequestLocalization(app.ApplicationServices.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);
            app.UseResponseCompression();

            app.UseRouting();

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
            loggerFactory.AddFile("Logs/LogSystem-{Date}.txt");

        }
    }
}
