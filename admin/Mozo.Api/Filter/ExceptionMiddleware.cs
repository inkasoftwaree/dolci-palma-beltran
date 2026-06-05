using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Api.Filter.LoggerManager;
using System;
using System.Net;
using System.Threading.Tasks;
using Mozo.Model;

namespace Mozo.Api.Filter
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILoggerManager _logger;

        public ExceptionMiddleware(RequestDelegate next, ILoggerManager logger)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Se detecto un error: {ex}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }




        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            string NoMensaje = exception.Message;
            string NoOrigen = exception.Source.Text();
            MensajeModel Mensaje;
            if (NoMensaje.Contains("|"))
            {
                int NuInicio = NoMensaje.IndexOf("|");
                int NuFinal = NoMensaje.LastIndexOf("|");
                NoMensaje = NoMensaje.Substring(NuInicio + 1, (NuFinal - NuInicio) - 1);
                Mensaje = new MensajeModel() { NoMensaje = NoMensaje, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro };
            }
            else
            {
                Mensaje = new MensajeModel() { NoMensaje = NoMensaje, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro };
            }

            Mensaje.CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro;


            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(Mensaje.Serializa());

        }

    }


    public static class ExceptionMiddlewareExtensions
    {
        public static void ConfigureCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
        }
    }


}
