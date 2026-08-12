//using Lab15_StudentPortalWeb.Constraints;
//using Lab15_StudentPortalWeb.Middleware;
//using Lab15_StudentPortalWeb.Models;
//using Lab15_StudentPortalWeb.Services;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;

//// LAB 16 — Lab ID: 35 | MAX_YEAR = 4 | MIN_GPA = 3.5 | INTAKE_CODE = itiC
//// LAB 17 — Lab ID: 35 | MIN_GPA_EDIT = 2.0 | MAX_YEAR_EDIT = 4

//namespace Lab15_StudentPortalWeb
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // =========================
//            // Services
//            // =========================
//            builder.Services.AddControllersWithViews();

//            builder.Services.AddDbContext<StudentPortalContext>(options =>
//            {
//                options.UseSqlServer(
//                    "Server=(localdb)\\MSSQLLocalDB;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");

//                options.LogTo(Console.WriteLine, LogLevel.Information);
//            });

//            // Singleton service (Lab 16)
//            builder.Services.AddSingleton<IYoussefStampService, YoussefStampService>();

//            // Custom route constraint
//            builder.Services.Configure<RouteOptions>(options =>
//            {
//                options.ConstraintMap.Add("intakecode", typeof(IntakeCodeConstraint));
//            });

//            var app = builder.Build();

//            // =========================
//            // Middleware Pipeline
//            // =========================
//            if (!app.Environment.IsDevelopment())
//            {
//                app.UseExceptionHandler("/Home/Error");
//                app.UseHsts();
//            }

//            app.UseHttpsRedirection();

//            app.UseRouting();

//            app.UseAuthorization();

//            // Static files
//            //app.MapStaticAssets();
//            app.UseStaticFiles();
//            // =========================
//            // Custom Middleware (Part F)
//            // =========================
//            //app.Use(async (context, next) =>
//            //{
//            //    var logger = context.RequestServices
//            //        .GetRequiredService<ILogger<Program>>();

//            //    logger.LogInformation($"[START] {context.Request.Path}");

//            //    if (context.Request.Path.Value != null &&
//            //        context.Request.Path.Value.Contains("/audit-35"))
//            //    {
//            //        logger.LogWarning($"[AUDIT] Youssef Khaled saw a request for {context.Request.Path}");
//            //    }

//            //    await next();

//            //    logger.LogInformation($"[END] {context.Request.Path}");
//            //});
//            app.UseMiddleware<RequestAuditMiddleware>();
//            app.MapGet("/audit-35/test", () => "Audit Route Works 🔥");
//            // =========================
//            // Routes
//            // =========================

//            // /roster
//            app.MapControllerRoute(
//                name: "roster",
//                pattern: "roster",
//                defaults: new { controller = "Students", action = "Index" });

//            // /students/top/1 → 4
//            app.MapControllerRoute(
//                name: "topStudents",
//                pattern: "students/top/{count:int:range(1,4)}",
//                defaults: new { controller = "Students", action = "Top" });

//            // /students/intake/itiC
//            app.MapControllerRoute(
//                name: "intakeStudents",
//                pattern: "students/intake/{code:intakecode}",
//                defaults: new { controller = "Students", action = "Intake" });

//            // Default
//            app.MapControllerRoute(
//            name: "default",
//            pattern: "{controller=Home}/{action=Index}/{id?}");
//            //.WithStaticAssets();

//            app.Run();
//        }
//    }
//}

using Microsoft.EntityFrameworkCore;
using Lab15_StudentPortalWeb.Constraints;
using Lab15_StudentPortalWeb.Models;

namespace Lab15_StudentPortalWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<
            Lab15_StudentPortalWeb.Services.IYoussefStampService,
            Lab15_StudentPortalWeb.Services.YoussefStampService>();
            builder.Services.AddRouting(options =>
            {
                options.ConstraintMap.Add(
                    "honourBand",
                    typeof(HonourBandConstraint));
            });

            builder.Services.AddDbContext<StudentPortalContext>(options =>
            {
                options.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");

                options.LogTo(Console.WriteLine, LogLevel.Information);
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "studentsList",
                pattern: "students",
                defaults: new
                {
                    controller = "Students",
                    action = "Index"
                });

            app.MapControllerRoute(
                name: "studentsDetails",
                pattern: "students/{id:int}",
                defaults: new
                {
                    controller = "Students",
                    action = "Details"
                });

            app.MapControllerRoute(
                name: "studentsByYear",
                pattern: "students/year/{year:int:range(1,4)}",
                defaults: new
                {
                    controller = "Students",
                    action = "ByYear"
                });

            app.MapControllerRoute(
                name: "studentsHonours",
                pattern: "students/honours/{band:honourBand}",
                defaults: new
                {
                    controller = "Students",
                    action = "Honours"
                });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}