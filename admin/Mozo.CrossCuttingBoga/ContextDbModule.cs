using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaBoga.Context;
using Mozo.DaBoga.Interface.UnitOfWork;
using Mozo.DaBoga.UnitOfWork;
using System;
using System.Reflection;


namespace Mozo.CrossCuttingBoga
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
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkDocumento>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkExpediente>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkMovimiento>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkMovimientoEstado>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkNotificacion>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkParte>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            //builder.RegisterType<UnitOfWork>().As<IUnitOfWorkBlog>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            //builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPermiso>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            // -> Aplicacion


            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppBoga")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppBoga")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppBoga")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppBoga")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
