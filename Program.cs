using ASA2.Models;
using Microsoft.EntityFrameworkCore;

namespace ASA2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=msi\\SQLEXPRESS;Initial Catalog=ASA02;Integrated Security=True;Pooling=False;Encrypt=False;TrustServerCertificate=True";

            builder.Services.AddDbContext<CustomContext>();
            //builder.Services.AddDbContext<Asa02Context>(options =>
            //    options.UseSqlServer(connectionString));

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

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}