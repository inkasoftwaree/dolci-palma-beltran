using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaEmpresa.Context;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using Mozo.DaEmpresa.UnitOfWork;
using System;
using System.Reflection;


namespace Mozo.CrossCuttingEmpresa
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
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkBandejaEntrada>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPregunta>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkHorario>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkBlog>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkBlogMensaje>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));


            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkEmpresa>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTipo>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPersona>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTelCor>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkCliente>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkServicioEmpresa>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            // -> Aplicacion

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppEmpresa")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppEmpresa")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppEmpresa")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppEmpresa")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
