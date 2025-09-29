using IKIEA.BL.Services;
using IKIEA.DL.Contexts;
using IKIEA.DL.Reposatories.DepartmentRepo;
using Microsoft.EntityFrameworkCore;

namespace IKIEA.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options=>

            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConnection"));
            }
            );
            builder.Services.AddScoped<I_Department_Repo, DepartmentReposatory>();

            builder.Services.AddScoped<IDepartmentServices, DepartmentServices>();
           
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
