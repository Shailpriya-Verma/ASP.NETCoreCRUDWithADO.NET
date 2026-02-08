using ASP.NETCoreWebApp.Middleware;
using ASP.NETCoreWebApp.Models;
using ASP.NETCoreWebApp.Models.BAL;

namespace ASP.NETCoreWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // *** Register DBHelper with AddSingleton(means single instance is created
            // *** and available throughout the application lifecycle)

            builder.Services.AddSingleton<DbHelper>();
            builder.Services.AddScoped<DAL>();
            builder.Services.AddScoped<EmployeeBAL>();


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

            //*** register custom middle
            app.UseMiddleware<CheckMidleware>();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
