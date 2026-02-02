using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Components;
using MinhaCasaMinhaDivida.Data;
using MinhaCasaMinhaDivida.Interfaces.Services;
using MinhaCasaMinhaDivida.Services;
using MudBlazor.Services;

namespace MinhaCasaMinhaDivida
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddMudServices();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<IHouseSourceService, HouseSourceService>();
            builder.Services.AddScoped<IRealEstateAgencyService, RealEstateAgencyService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
