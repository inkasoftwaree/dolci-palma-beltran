using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaMaestro.Context;
using Mozo.DaMaestro.Interface.UnitOfWork;
using Mozo.DaMaestro.UnitOfWork;
using System;
using System.Reflection;
using System.Security.Claims;

namespace Mozo.CrossCuttingMaestro
{
    public class ContextDbModule : Autofac.Module
    {
        public static IConfiguration Configuration;

        //public static ClaimsPrincipal User;
        protected override void Load(ContainerBuilder builder)
        {
            string connectionString = Configuration.GetSection("ConnectionStrings:CnMozo").Value;
            

            //Context           
            builder.RegisterType<CertificadoDbContext>().Named<IDbContext>("context").WithParameter("connstr", connectionString).InstancePerLifetimeScope();

            //Resolver UnitOfWork
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTipo>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTipoGeneral>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkLocal>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkEmpresa>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkUbigeo>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPersona>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPersonaExternal>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTelCor>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkParametro>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkTipoPersona>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));
            // -> Aplicacion

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppMaestro")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppMaestro")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppMaestro")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppMaestro")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
