using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using BrigaderiaStock.Models; 

namespace BrigaderiaStock
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            
            services.AddDbContext<BrigaderiaStockContext>(options => 
                options.UseSqlite(Configuration.GetConnectionString("BrigaderiaStockContext")));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                // CORREÇÃO: Mapeamento explícito de rotas para habilitar os Tag Helpers (asp-action, asp-route-id)
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Categoria}/{action=Index}/{id?}"); // Definido Categoria como a tela inicial padrão
            });
        }
    }
}

