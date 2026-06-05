using Autofac;
using Boga.Filtro;
using Boga.helper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mozo.AppEmpresa.SelectListItem;
using System;
using System.Globalization;

namespace Boga
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            CultureInfo cultureInfo = new CultureInfo("es-PE");


            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddControllersWithViews().AddRazorRuntimeCompilation(); // Para editar y continuar
            services.AddRazorPages();
            services.AddMemoryCache();

            services.AddTransient<Maestro.Tipo>();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);//You can set Time

            });

            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.WriteIndented = true;
                options.JsonSerializerOptions.IgnoreNullValues = true;
            });

            services.AddMvc()
                // .SetCompatibilityVersion(CompatibilityVersion.Version_2_2)
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var problems = new CustomBadRequest(context);
                        return new BadRequestObjectResult(problems);
                    };
                });


            services.Configure<ApiBehaviorOptions>(a =>
            {
                a.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetails = new CustomBadRequest(context);
                    return new BadRequestObjectResult(problemDetails)
                    {
                        ContentTypes = { "application/problem + json", "application/problem + xml" }
                    };
                };
            });
            services.AddCors();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IPathProvider, PathProvider>();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                //app.UseBrowserLink();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            //app.UseCookiePolicy();
            app.UseSession();




            //app.UseMiddleware(typeof(Filtro.ManejoErroresApi));

            app.UseRouting();



            IHttpContextAccessor httpContextAccessor = app.ApplicationServices.GetRequiredService<IHttpContextAccessor>();
            Url2.Configure(httpContextAccessor);

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });




            Yoo.Services = app.ApplicationServices;


        }








        public void ConfigureContainer(ContainerBuilder builder)
        {
            //Register Types


            Mozo.CrossCuttingEmpresa.BootstrapperContainer.Configuration = Configuration;
            Mozo.CrossCuttingEmpresa.BootstrapperContainer.Register(builder);
        }






    }
}
