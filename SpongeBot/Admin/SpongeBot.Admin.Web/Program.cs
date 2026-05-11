using NgSoftware.SpongeBot.Admin.Web.DI;
using NgSoftware.SpongeBot.Admin.Web.Filters;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;
using NgSoftware.SpongeBot.Context;
using NgSoftware.SpongeBot.Context.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using NgSoftware.SpongeBot.Admin.Web.Infrastructures;
using NgSoftware.SpongeBot.Admin.Web.Infrastructures.Routing;

namespace NgSoftware.SpongeBot.Admin.Web;

/// <summary>
/// Основной класс
/// </summary>
public class Program
{
    /// <summary>
    /// Точка входа
    /// </summary>
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        if (args.Length > 1 && args.Contains(SpongeBotDesignTimeContextFactory.MigrateDatabaseKey))
        {
            await SpongeBotContextFactory.Migrate(args);
            return;
        }

        // Add services to the container.
        builder.Services.AddControllersWithViews(opts =>
        {
            opts.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseRouteTransformer()));
            opts.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
            opts.Filters.Add<SpongeBotExceptionFilter>();
        });
        builder.Services.AddSpongeBotContext(builder.Environment.IsDevelopment());
        builder.Services.RegisterModule<ApiModule>();
        builder.Services.ConfigureAdminServices(builder.Configuration);

        // Добавление аутентификации и конфигурация куки
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "UserLoginCookie";
                options.LoginPath = "/Admin/Login";
                options.AccessDeniedPath = "/Admin/Login";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = true;
            });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        // Добавление middleware аутентификации и авторизации
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}
