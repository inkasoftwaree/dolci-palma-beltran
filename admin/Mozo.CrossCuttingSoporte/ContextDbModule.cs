using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaSoporte.Context;
using Mozo.DaSoporte.Interface.UnitOfWork;
using Mozo.DaSoporte.UnitOfWork;
using System;
using System.Reflection;


namespace Mozo.CrossCuttingSoporte
{
    public class ContextDbModule : Autofac.Module
    {
        public static IConfiguration Configuration;
        protected override void Load(ContainerBuilder builder)
        {
            string connectionString = Configuration.GetSection("ConnectionStrings:CnMozo").Value;

            //Context           
            builder.RegisterType<CertificadoDbContext>().Named<IDbContext>("context").WithParameter("connstr", connectionString).InstancePerLifetimeScope();

            //Resolver UnitOfWork
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkSoporte>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            //builder.RegisterType<UnitOfWork>().As<IUnitOfWorkSoporteDetalle>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkSeguimiento>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkReporte>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkEstadistica>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            //builder.RegisterType<UnitOfWork>().As<IUnitOfWorkClasificacionDetalle>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
          
            // -> Aplicacion


            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSoporte")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSoporte")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSoporte")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSoporte")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
