using Autofac;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Mozo.Comun.Helper.Enu;
using Mozo.Filtro;
using Mozo.Filtro.LoggerManager;
using NLog;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Primitives;
using Mozo.Helper;


namespace Mozo
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            LogManager.LoadConfiguration(string.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            Configuration = configuration;
            Yo.Configuration = configuration;

            CultureInfo cultureInfo = new CultureInfo("es-PE");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;



            //IConfigurationRoot configuration = builder.Build();



            //var builder = new ConfigurationBuilder()
            //.SetBasePath(configuration. .ContentRootPath)
            //.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            //  Configuration = builder.Build();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {             
            services.AddCors();

            services.AddSingleton<ILoggerManager, LoggerManager>();                      

            services.AddControllersWithViews(
                options =>
                {
                    options.Filters.Add(typeof(MvcFilterAction));
                }
            ).AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.WriteIndented = true;
                options.JsonSerializerOptions.IgnoreNullValues = true;
            }).AddRazorRuntimeCompilation(); // Para editar y continuar


            services.AddRazorPages();
            services.AddMemoryCache();
            //services.AddDistributedMemoryCache();

            services.AddTransient<AuthenticationDelegatingHandler>();
            services.AddTransient<AuthenticationAnonymousDelegatingHandler>();

            //services.AddTransient<CtlUploadViewComponent>();

            string Url = Configuration.GetSection("AppSettings").GetSection("UrlServicio").Value;
            services.AddHttpClient("Api", client =>
            {
                client.BaseAddress = new Uri(Url);
            }).AddHttpMessageHandler<AuthenticationDelegatingHandler>();

            services.AddHttpClient("ApiA", client =>
            {
                client.BaseAddress = new Uri(Url);
            }).AddHttpMessageHandler<AuthenticationAnonymousDelegatingHandler>();



            //services.AddScoped<HttpClientService>();
            //services.AddHttpClient<HttpClientService>(client =>
            //{
            //    client.BaseAddress = new Uri(Url);
            //}).AddHttpMessageHandler<AuthenticationDelegatingHandler2>();

            //services.Configure<CookiePolicyOptions>(options =>
            //{
            //    // This lambda determines whether user consent for non-essential cookies is needed for a given request.
            //    options.CheckConsentNeeded = context => false;
            //    options.MinimumSameSitePolicy = SameSiteMode.None;
            //});

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });



            //services.AddScoped<Authentication>();
        
            //services.AddAuthorization(options =>
            //{
            //    AuthorizationPolicyBuilder defaultAuthorizationPolicyBuilder = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme);
            //    defaultAuthorizationPolicyBuilder = defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();
            //    options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();                
            //});


            //services.AddAuthentication(options => {
            //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //}).AddJwtBearer(options =>
            //   {
            //       options.RequireHttpsMetadata = false;
            //       options.SaveToken = true;
            //       options.TokenValidationParameters = UtilityJwt.TokenParametro();
            //       options.EventsType = typeof(Authentication);
            //   }
            // );


            //services.AddTransient<_IPaginaService ,_PaginaService>();

            services.AddHttpContextAccessor();
            //End Implement Web Token

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //services.AddSingleton<IPathProvider, PathProvider>();

        }
  
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors(builder => builder
              .AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());

        

            if (env.IsDevelopment())
            {
                //app.UseBrowserLink();
                app.UseDeveloperExceptionPage();

            }
            //else
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //}


            app.ConfigureCustomExceptionMiddleware();

      

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCookiePolicy();
            app.UseSession();

            //app.UseMiddleware(typeof(ManejoErroresApi));

            //app.Use(async (context, next) =>
            //{
            //    string JWToken = context.Session.GetString(EnuCommon.GLOBAL_NAME_SESSION_TOKEN);
            //    if (!string.IsNullOrEmpty(JWToken))
            //    {
            //        StringValues s = new StringValues("Bearer " + JWToken);
            //        context.Request.Headers.Add("Authorization", s);
            //        //context.Request.Headers.Add("WWW-Authenticate",  "Bearer " + JWToken);
            //        //
            //    }
            //    await next();
            //});


            app.UseAuthentication();

            app.UseAuthorization();

            IHttpContextAccessor httpContextAccessor = app.ApplicationServices.GetRequiredService<IHttpContextAccessor>();
            Url2.Configure(httpContextAccessor);
            app.UseEndpoints(endpoints =>
            {


                endpoints.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

                endpoints.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller}/{action}/{id?}", defaults: new { action = "Index" });


                endpoints.MapAreaControllerRoute(name: "SeguridadRuta", "Seguridad", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "MaestroRuta", "Maestro", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "EmpresaRuta", "Empresa", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "BogaRuta", "Boga", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "SoporteRuta", "Soporte", pattern: "{controller}/{action}/{id?}");



                endpoints.MapAreaControllerRoute(name: "SeguridadUsuarioRuta", "SeguridadUsuario", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "MaestroUsuarioRuta", "MaestroUsuario", pattern: "{controller}/{action}/{id?}");

                endpoints.MapAreaControllerRoute(name: "CondominioRuta", "Condominio", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "SoporteRuta", "Soporte", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "GastoRuta", "Gasto", pattern: "{controller}/{action}/{id?}");
                endpoints.MapAreaControllerRoute(name: "SoporteRuta", "Soporte", pattern: "{controller}/{action}/{id?}");

                endpoints.MapControllerRoute(name: "SeguridadRutaApi", pattern: "Seguridad/{controller}/{action}");
                endpoints.MapControllerRoute(name: "MaestroRutaApi", pattern: "Maestro/{controller}/{action}");
                endpoints.MapControllerRoute(name: "SeguridadUsuarioRutaApi", pattern: "SeguridadUsuario/{controller}/{action}");
                endpoints.MapControllerRoute(name: "MaestroUsuarioRutaApi", pattern: "MaestroUsuario/{controller}/{action}");

                endpoints.MapControllerRoute(name: "EmpresaRutaApi", pattern: "Empresa/{controller}/{action}");
                endpoints.MapControllerRoute(name: "BogaRutaApi", pattern: "Boga/{controller}/{action}");
                endpoints.MapControllerRoute(name: "SoporteRutaApi", pattern: "Soporte/{controller}/{action}");




                endpoints.MapControllerRoute(name: "CondominioRutaApi", pattern: "Condominio/{controller}/{action}");
                endpoints.MapControllerRoute(name: "GastoRutaApi", pattern: "Gasto/{controller}/{action}");

                //endpoints.MapAreaControllerRoute(name: "WebApiDefault", "Maestro",  pattern: "{area:exists}/{controller}/{action}/{id?}");

                endpoints.MapControllers();
                endpoints.MapRazorPages();


            });


            Yo.Services = app.ApplicationServices;
        }


        //public void ConfigureContainer(ContainerBuilder builder)
        //{
        //    //Register Types



        //    CrossCuttingMaestro.BootstrapperContainer.Configuration = Configuration;
        //    CrossCuttingMaestro.BootstrapperContainer.Register(builder);

        //    CrossCuttingSeguridad.BootstrapperContainer.Configuration = Configuration;
        //    CrossCuttingSeguridad.BootstrapperContainer.Register(builder);

        //    CrossCuttingBoga.BootstrapperContainer.Configuration = Configuration;
        //    CrossCuttingBoga.BootstrapperContainer.Register(builder);

        //    CrossCuttingEmpresa.BootstrapperContainer.Configuration = Configuration;
        //    CrossCuttingEmpresa.BootstrapperContainer.Register(builder);


        //    CrossCuttingSoporte.BootstrapperContainer.Configuration = Configuration;
        //    CrossCuttingSoporte.BootstrapperContainer.Register(builder);

        //}


    }
}
