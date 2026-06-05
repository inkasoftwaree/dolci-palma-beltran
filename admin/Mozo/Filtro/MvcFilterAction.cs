using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mozo.Model;

namespace Mozo.Filtro
{
    public class MvcFilterAction : IActionFilter//, IAuthorizationFilter
    {
        private bool IsAjaxRequest(ActionExecutingContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (context.HttpContext.Request.Query["X-Requested-With"] == "XMLHttpRequest")
                return true;
            if (context.HttpContext.Request.Headers != null)
                return context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            return false;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //if (!context.ModelState.IsValid)
            //{
            //    context.Result = new BadRequestObjectResult(new ApiBadRequestResponse(context.ModelState));
            //    return;
            //}

           

            //return;
            RouteValueDictionary rv = context.RouteData.Values;
            object NoArea, NoControlador, NoAccion;
            rv.TryGetValue("area", out NoArea);
            rv.TryGetValue("controller", out NoControlador);
            rv.TryGetValue("action", out NoAccion);                     

            bool FlAllowAnonymous = context.ActionDescriptor.EndpointMetadata.Any(em => em.GetType() == typeof(AllowAnonymousAttribute)); //< -- Here it is
            if (FlAllowAnonymous) return;


            //if (PaginasExceptuadas(NoArea.Text(), NoControlador.Text(), NoAccion.Text())) { return; }


            GlobalSessionModel GlobalSession = Yo.GetCredential();


            if (GlobalSession != null)
            {


                //End Verify Authotization

                if (Yo.FindPage(NoArea.Text(), NoControlador.Text(), NoAccion.Text()) == false)
                {
                    return;
                    if (IsAjaxRequest(context))
                    {
                        var data = new
                        {
                            success = false,
                            error = true,
                            message = new MensajeModel() { NoMensaje = "No tiene permiso para acceder a esta pagina", CoTipoMensaje= EnuCommon.CoTipoMensaje.Advertencia }.Serializa()
                        };
                        context.Result = new JsonResult(data);

                    }
                    else
                    {
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary{
                                        { "controller", "Account" },
                                        { "action", "NoAcceso" },
                                        { "area","" }
                        });

                    }
                }
            }
            else
            {
                StringValues Header;
                context.HttpContext.Request.Headers.TryGetValue("Authorization", out Header);

                if (Header.Count == 0)
                {

                    context.Result = new RedirectToRouteResult(new RouteValueDictionary{
                    { "controller", "Account" },
                    { "action", "Logout" },
                    { "area","" }
                });
                }


            }
       
        
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // do something after the action executes
        }


        //private static bool PaginasExceptuadas(string NoArea, string NoControlador, string NoAccion)
        //{
        //    bool Fl = false;
        //    List<PaginaExceptuada> PaginaCol = new List<PaginaExceptuada>();
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "Login"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "LoginAdmin"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "Registro"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "AcercaDe"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "RecobraClave"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "NoAcceso"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "Logout"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Account", "Error"));

        //    //PaginaCol.Add(new PaginaExceptuada(null, "Account", "Salir"));
        //    //PaginaCol.Add(new PaginaExceptuada(null, "Account", "Inicio"));



        //    //PaginaCol.Add(new PaginaExceptuada(null, "Account", "PaginaIncorrecta"));

        //    PaginaCol.Add(new PaginaExceptuada(null, "Manage", "*"));

        //    PaginaCol.Add(new PaginaExceptuada(null, "Home", "Index"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Home", "About"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "Home", "Contact"));

        //    PaginaCol.Add(new PaginaExceptuada(null, "Mensaje", "Index"));
        //    PaginaCol.Add(new PaginaExceptuada(null, "CtlUpload", "Index"));

        //    List<ServicioWebExceptuado> ServicioWebCol = new List<ServicioWebExceptuado>();
        //    ServicioWebCol.Add(new ServicioWebExceptuado(null, "FuncionesApi", "*"));
        //    ServicioWebCol.Add(new ServicioWebExceptuado(null, "CtlUploadApi", "*"));
        //    ServicioWebCol.Add(new ServicioWebExceptuado(null, "EmpresaApi", "GetByIdArchivo"));
        //    ServicioWebCol.Add(new ServicioWebExceptuado(null, "PersonaApi", "GetByIdArchivo"));

        //    ServicioWebCol.Add(new ServicioWebExceptuado(null, "AccountApi", "Login"));

        //    //"FuncionesApi"


        //    PaginaExceptuada Pagina = PaginaCol.Find(x => x.NoArea == NoArea && x.NoControlador == NoControlador && (x.NoAccion == NoAccion || x.NoAccion == "*"));
        //    if (Pagina != null)
        //    {
        //        Fl = true;
        //    }
        //    else
        //    {
        //        ServicioWebExceptuado ServicioWeb = ServicioWebCol.Find(x => x.NoArea == NoArea && x.NoControlador == NoControlador && (x.NoAccion == NoAccion || x.NoAccion == "*"));
        //        if (ServicioWeb != null)
        //        {
        //            Fl = true;
        //        }
        //    }
        //    return Fl;
        //}

        //public void OnAuthorization(AuthorizationFilterContext context)
        //{
        //    return;

        //    GlobalSessionModel SessionModel = Yo.GetCredential();

        //    if (SessionModel != null)
        //    {
        //        //Validation cannot take place without any permissions so returning unauthorized
        //        //context.Result = new UnauthorizedResult();
        //        return;
        //    }

        //    context.Result = new UnauthorizedResult();
        //    return;
        //}
    }

    //public class MvcFilterAsynAction : IAsyncActionFilter
    //{

    //    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    //    {
    //        // do something before the action executes
    //        var resultContext = await next();
    //        // do something after the action executes; resultContext.Result will be set
    //    }




    //}


    //public class PaginaExceptuada
    //{
    //    public string NoControlador { get; set; }
    //    public string NoAccion { get; set; }
    //    public string NoArea { get; set; }
    //    public PaginaExceptuada(string _NoArea, string _NoControlador, string _NoAccion)
    //    {
    //        NoControlador = _NoControlador;
    //        NoAccion = _NoAccion;
    //        NoArea = _NoArea;
    //    }
    //}



    //public class ServicioWebExceptuado
    //{
    //    public string NoAccion { get; set; }
    //    public string NoArea { get; set; }
    //    public string NoControlador { get; set; }
    //    public ServicioWebExceptuado(string _NoArea, string _NoControlador, string _NoAccion)
    //    {
    //        NoControlador = _NoControlador;
    //        NoAccion = _NoAccion;
    //        NoArea = _NoArea;

    //    }
    //}


}
