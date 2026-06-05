using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mozo.Api.Filter;
using Mozo.Api.Filter.LoggerManager;
using Mozo.Comun.Data;
using Mozo.Comun.Helper;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;

using NLog;

namespace Mozo.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            LogManager.LoadConfiguration(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            Configuration = configuration;
            Accessor.Configuration = configuration;

            CultureInfo cultureInfo = new CultureInfo("es-PE");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors();
            services.AddSingleton<ILoggerManager, LoggerManager>();


            services.AddControllers(options =>
            {
                options.Filters.Add(new MvcFilterAction());
            }).AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.WriteIndented = true;
                options.JsonSerializerOptions.IgnoreNullValues = true;
            });
            //services.AddProblemDetails(opts =>
            //{
            //    // Control when an exception is included
            //    opts.IncludeExceptionDetails = (ctx, ex) =>
            //    {
            //        // Fetch services from HttpContext.RequestServices
            //        var env = ctx.RequestServices.GetRequiredService<IHostEnvironment>();
            //        return env.IsDevelopment() || env.IsStaging();
            //    };
            //});
            services.AddMemoryCache();
            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });



            services.AddScoped<Authentication>();

            services.AddAuthorization(options =>
            {
                AuthorizationPolicyBuilder defaultAuthorizationPolicyBuilder = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme);
                defaultAuthorizationPolicyBuilder = defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();
                options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();
            });

            //services.AddAuthorization();
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = UtilityJwt.TokenParametro();
                options.EventsType = typeof(Authentication);
            }
             );
           
            services.AddHttpContextAccessor();
            //services.AddHttpContextAccessor();
            //services.AddTransient< BaseUnitOfWork>();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors(builder => builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            //if (env.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/error-local-development");
            //}
            //else
            //{
            //    app.UseExceptionHandler("/error");
            //}
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }


            //app.UseExceptionHandler(errorApp =>
            //{
            //    errorApp.Run(async context =>
            //    {
            //        context.Response.StatusCode = 500; // or another Status accordingly to Exception Type
            //        context.Response.ContentType = "application/json";

            //        var error = context.Features.Get<IExceptionHandlerFeature>();
            //        if (error != null)
            //        {
            //            var ex = error.Error;

            //            await context.Response.WriteAsync(new MensajeModel()
            //            {
            //                CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro,
            //                StatusCode = context.Response.StatusCode,
            //            //Code = < your custom code based on Exception Type >,
            //                NoMensaje = ex.Message // or your custom message
            //                // other custom data
            //            }.Serializa(), Encoding.UTF8); ;
            //        }
            //    });
            //});
            app.ConfigureCustomExceptionMiddleware();

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseCookiePolicy();
            app.UseSession();


            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //IHttpContextAccessor httpContextAccessor = app.ApplicationServices.GetRequiredService<IHttpContextAccessor>();
           // Accessor.Services = app.ApplicationServices;


        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            //Register Types



            CrossCuttingMaestro.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingMaestro.BootstrapperContainer.Register(builder);

            CrossCuttingSeguridad.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingSeguridad.BootstrapperContainer.Register(builder);

            CrossCuttingBoga.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingBoga.BootstrapperContainer.Register(builder);

            CrossCuttingEmpresa.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingEmpresa.BootstrapperContainer.Register(builder);


            CrossCuttingSoporte.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingSoporte.BootstrapperContainer.Register(builder);

            CrossCuttingLogin.BootstrapperContainer.Configuration = Configuration;
            CrossCuttingLogin.BootstrapperContainer.Register(builder);

        }


    }
}
