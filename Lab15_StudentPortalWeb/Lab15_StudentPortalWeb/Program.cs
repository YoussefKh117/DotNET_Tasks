using Lab15_StudentPortalWeb.Models;
using Lab15_StudentPortalWeb.Services;
using Lab15_StudentPortalWeb.Constraints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

// LAB 16 — Lab ID: 35 | MAX_YEAR = 4 | MIN_GPA = 3.5 | INTAKE_CODE = itiC
// The default route is placed last so it does not override more specific routes.

namespace Lab15_StudentPortalWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register DbContext (Dependency Injection)
            builder.Services.AddDbContext<StudentPortalContext>(options =>
            {
                options.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");

                options.LogTo(Console.WriteLine, LogLevel.Information);
            });

            // Lab ID = 35
            // 35 % 3 = 2 -> Singleton
            builder.Services.AddSingleton<IYoussefStampService, YoussefStampService>();
            builder.Services.Configure<RouteOptions>(options =>
            {
                options.ConstraintMap.Add("intakecode", typeof(IntakeCodeConstraint));
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            // Static files
            app.MapStaticAssets();

            // ============================
            // Part F Middleware
            // (Moved after MapStaticAssets)
            // ============================
            app.Use(async (context, next) =>
            {
                Console.WriteLine($"[START] {context.Request.Path}");

                if (context.Request.Path.Value != null &&
                    context.Request.Path.Value.Contains("/audit-35"))
                {
                    Console.WriteLine($"[AUDIT] Youssef Khaled saw a request for {context.Request.Path}");
                }

                await next();

                Console.WriteLine($"[END] {context.Request.Path}");
            });

            // Part B - roster
            app.MapControllerRoute(
                name: "roster",
                pattern: "roster",
                defaults: new { controller = "Students", action = "Index" });

            app.MapControllerRoute(
            name: "topStudents",
            pattern: "students/top/{count:int:range(1,4)}",
            defaults: new { controller = "Students", action = "Top" });

            // intake route
            app.MapControllerRoute(
                name: "intakeStudents",
                pattern: "students/intake/{code:intakecode}",
                defaults: new { controller = "Students", action = "Intake" });

            // Default route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();


            app.Run();
        }
    }
}