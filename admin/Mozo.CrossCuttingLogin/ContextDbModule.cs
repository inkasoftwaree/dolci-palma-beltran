using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaLogin.Context;
using Mozo.DaLogin.Interface.UnitOfWork;
using Mozo.DaLogin.UnitOfWork;
using System;
using System.Reflection;


namespace Mozo.CrossCuttingLogin
{
    public class ContextDbModule : Autofac.Module
    {
        public static IConfiguration Configuration;
        protected override void Load(ContainerBuilder builder)
        {
            string connectionString = Configuration.GetSection("ConnectionStrings:CnMozo").Value;

            //Context          
            // Autofac.Core.Parameter dd = new Autofac.Core.Parameter() { };
            //object sample = new { sss= connectionString, rrr ="eeeeeee" };

            builder.RegisterType<CertificadoDbContext>().Named<IDbContext>("context").WithParameter("connstr", connectionString).InstancePerLifetimeScope();

            //builder.RegisterType<CertificadoDbContext>().Named<IDbContext>("context").WithParameter("pepe", "Hola").InstancePerLifetimeScope();

            //Resolver UnitOfWork
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkMenu>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkModuloUsuario>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
                       
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkIngreso>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPagina>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPermiso>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

           

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppLogin")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppLogin")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppLogin")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppLogin")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
