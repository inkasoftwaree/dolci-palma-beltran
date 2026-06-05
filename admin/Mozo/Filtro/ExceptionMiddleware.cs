using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Filtro.LoggerManager;
using Mozo.Model;
using System;
using System.Net;
using System.Threading.Tasks;


namespace Mozo.Filtro
{
    public static class AjaxExtension
    {
        //HttpRequest Extension method to check if the incoming request is an AJAX call - JRozario 
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            if (request.Headers != null)
            {
                if (request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return true;
                }
                else if (request.RouteValues["controller"].Text().Contains("Api"))
                {
                    return true;
                }
            }
            return false;
        }
    }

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

            //var rv = context.Request.RouteValues.Values;

            //string dd = context.RouteData.DataTokens["area"].Text(); ;

            //object NoArea, NoControlador, NoAccion;

            string NoControlador = context.Request.RouteValues["controller"].Text();
            string NoAction = context.Request.RouteValues["action"].Text();

            //string page = $"{rv["page"]}".ToLowerInvariant();

            //rv.TryGetValue("area", out NoArea);}
            //rv.TryGetValue("controller", out NoControlador);
            //rv.TryGetValue("action", out NoAccion);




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
            Mensaje.CoEstado = context.Response.StatusCode;


            //string matchText = "JSON";

            //bool requiresJsonResponse = context.Request
            //                                    .GetTypedHeaders()
            //                                    .Accept
            //                                    .Any(t => t.Suffix.Value?.ToUpper() == matchText
            //                                              || t.SubTypeWithoutSuffix.Value?.ToUpper() == matchText);


            if (context.Request.IsAjaxRequest())
            {
                //context.Response.ContentType = "application/json; charset=utf-8";

                //if (!respondWithJsonErrorDetails)
                //    json = JsonConvert.SerializeObject(new
                //    {
                //        Title = "Unexpected Error"
                //                                           ,
                //        Status = statusCode
                //    });
                //await context.Response
                //                .WriteAsync(json, Encoding.UTF8);

                //context.Response.ContentType = "application/json; charset=utf-8";
                //return context.Response.WriteAsync(Mensaje.Serializa());

                context.Response.ContentType = "application/json";

                //var response = new ApiResponse(context.Response.StatusCode);

                //var json = JsonConvert.SerializeObject(response);

                //return context.Response.WriteAsync(json);


                return context.Response.WriteAsync(Mensaje.Serializa());

                // return Task.CompletedTask;

            }
            else
            {
                context.Response.Redirect(Url2.Get("Error", "Account"));


                //context.Features.Set<MensajeModel>(Mensaje);
                Task.FromResult(Mensaje);

                return Task.CompletedTask;



                //await Task.CompletedTask;
            }

            //return context.Response.WriteAsync(result);

            //return context.Response.WriteAsync(Mensaje.Serializa());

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
