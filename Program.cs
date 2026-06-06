using Bilet15Exam.DAL;
using Microsoft.EntityFrameworkCore;

namespace Bilet15Exam
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer("Server=DESKTOP-F7T1LU4;Database=Bilet18;Trusted_Connection=true;Encrypt=false");
            });
            var app = builder.Build();

            app.UseStaticFiles();


            app.MapControllerRoute(
                name: "admin",
                pattern: "{area:exists}/{controller=home}/{action=index}/{id?}"
                );

            app.MapControllerRoute(
                name: "default",
                pattern:"{controller=home}/{action=index}/{id?}"
                );

            app.Run();
        }
    }
}
