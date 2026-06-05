using Autofac;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace Mozo.CrossCuttingMaestro
{
    public static class BootstrapperContainer
    {
        public static IConfiguration Configuration;

        //public static ClaimsPrincipal Configuration;

        public static void Register(ContainerBuilder builder)
        {
            //Add Context
            ContextDbModule.Configuration = Configuration;
            builder.RegisterModule<ContextDbModule>();

        }
    }
}
