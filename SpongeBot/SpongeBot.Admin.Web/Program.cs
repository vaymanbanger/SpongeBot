using Microsoft.AspNetCore.Authentication.Cookies;
using NgSoftware.SpongeBot.Admin.Web.Infrastructure;

namespace NgSoftware.SpongeBot.Admin.Web;

/// <summary>
/// Основной класс
/// </summary>
public class Program
{
    /// <summary>
    /// Точка входа
    /// </summary>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.ConfigureAdminServices(builder.Configuration);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        // Добавление аутентификации и конфигурация куки
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "UserLoginCookie";
                options.LoginPath = "/Admin/Login";
                options.AccessDeniedPath = "/Admin/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = true;
            });

        // Регистрация службы доступа к контексту HTTP в DI
        builder.Services.AddHttpContextAccessor();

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
            pattern: "{controller=Admin}/{action=Login}/{id?}");

        app.Run();
    }
}
