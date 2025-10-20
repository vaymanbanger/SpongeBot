using NgSoftware.SpongeBot.Admin.Web.DI;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;
using NgSoftware.SpongeBot.Context;
using NgSoftware.SpongeBot.Context.Extensions;

namespace NgSoftware.SpongeBot.Admin.Web;

/// <summary>
/// Программа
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
        builder.Services.AddControllersWithViews();
        builder.Services.AddSpongeBotContext(builder.Environment.IsDevelopment());
        builder.Services.RegisterModule<ApiModule>();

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

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}
