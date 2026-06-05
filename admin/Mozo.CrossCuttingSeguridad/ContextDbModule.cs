using Autofac;
using Microsoft.Extensions.Configuration;
using Mozo.Comun.Data;
using Mozo.DaSeguridad.Context;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using Mozo.DaSeguridad.UnitOfWork;
using System;
using System.Reflection;


namespace Mozo.CrossCuttingSeguridad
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

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkModulo>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkModuloUsuario>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPagina>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPerfil>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPerfilPrivilegio>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPermiso>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkPermisoExternal>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));

            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkEmpresaModulo>().WithParameter((c, p) => true, (c, p) => p.ResolveNamed<IDbContext>("context"));



            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSeguridad")))
                .Where(t => t.Name.EndsWith("Service", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSeguridad")))
                .Where(t => t.Name.EndsWith("Config", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSeguridad")))
                .Where(t => t.Name.EndsWith("Caller", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load(new AssemblyName("Mozo.AppSeguridad")))
                .Where(t => t.Name.EndsWith("Security", StringComparison.Ordinal) && t.GetTypeInfo().IsClass)
                .AsImplementedInterfaces();


        }
    }
}
