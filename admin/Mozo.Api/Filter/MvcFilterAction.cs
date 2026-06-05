using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Mozo.Api.Filter
{
    public class MvcFilterAction : IActionFilter//, IAuthorizationFilter
    {
        //private void EvaluateValidationAttributes(ParameterInfo parameter, object argument, ModelStateDictionary modelState)
        //{
        //    var validationAttributes = parameter.CustomAttributes;

        //    foreach (var attributeData in validationAttributes)
        //    {
        //        var attributeInstance = CustomAttributeExtensions.GetCustomAttribute(parameter, attributeData.AttributeType);

        //        var validationAttribute = attributeInstance as ValidationAttribute;

        //        if (validationAttribute != null)
        //        {
        //            var isValid = validationAttribute.IsValid(argument);
        //            if (!isValid)
        //            {
        //                modelState.AddModelError(parameter.Name, validationAttribute.FormatErrorMessage(parameter.Name));
        //            }
        //        }
        //    }
        //}

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //return;
            RouteValueDictionary rv = context.RouteData.Values;
            object NoArea, NoControlador, NoAccion;
            rv.TryGetValue("area", out NoArea);
            rv.TryGetValue("controller", out NoControlador);
            rv.TryGetValue("action", out NoAccion);                     

            bool FlAllowAnonymous = context.ActionDescriptor.EndpointMetadata.Any(em => em.GetType() == typeof(AllowAnonymousAttribute)); //< -- Here it is
            if (FlAllowAnonymous) return;

            //if (!context.ModelState.IsValid)
            //{
            //    context.Result = new BadRequestObjectResult(new ApiBadRequestResponse(context.ModelState));
            //}

            //var userId = context.HttpContext.User;

            //public static IList<Claim> GetClaim(PermisoModel c)
            //{
            //    return new List<Claim>
            //    {
            //        new Claim("CoEmpresa" , c.CoEmpresa.Text()),
            //        new Claim("CoPermiso" , c.CoPermiso.Text()),
            //        new Claim("CoPersona" , c.CoPersona.Text()),
            //        new Claim("NoUsuario" , c.NoUsuario.Text()),
            //        new Claim("CoIngreso" , c.CoIngreso.Text())
            //    };
            //}

            //GlobalSessionModel GlobalSession = null;
          
            //if (claim != null)
            //{
            //    GlobalSession = new GlobalSessionModel();
            //    GlobalSession.CoEmpresa = context.HttpContext.User.Claims.First(x => x.Type == "CoEmpresa").Value.Num();
            //    GlobalSession.CoPermiso = context.HttpContext.User.Claims.First(x => x.Type == "CoPermiso").Value.Num();
            //    GlobalSession.CoPersona = context.HttpContext.User.Claims.First(x => x.Type == "CoPersona").Value.Num();                               
            //    GlobalSession.NoUsuario = context.HttpContext.User.Claims.First(x => x.Type == "NoUsuario").Value;                
            //    GlobalSession.FeIssued = long.Parse(context.HttpContext.User.Claims.First(claim => claim.Type == "iat").Value);
            //    GlobalSession.FeExpiration = long.Parse(context.HttpContext.User.Claims.First(claim => claim.Type == "exp").Value);
            //}

            Accessor.CoEmpresa = null;
            Accessor.CoPermiso = null;
            Accessor.CoPersona = null;
            Accessor.NoUsuario = null;
            Accessor.CoIngreso = null;
            Accessor.FeUtcIssued = null;
            Accessor.FeUtcExpiration = null;

            Claim claimCoPersona = context.HttpContext.User.Claims.First(x => x.Type == "CoPersona");
            if (claimCoPersona != null)
            {
                ControllerActionDescriptor descriptor = context.ActionDescriptor as ControllerActionDescriptor;
                if (descriptor != null)
                {
                    ParameterInfo[] parameters = descriptor.MethodInfo.GetParameters();
                    foreach (ParameterInfo parameter in parameters)
                    {
                        //IDictionary<string, object> argument = (IDictionary<string, object>) context.ActionArguments[parameter.Name];
                        var argument =  context.ActionArguments[parameter.Name];
                        Type t = argument.GetType();
                        PropertyInfo propiedad = t.GetProperty("CoUsuarioLogin");
                        if (propiedad != null)
                        {
                            propiedad.SetValue(argument, int.Parse(claimCoPersona.Value) , null);
                        }
                    }
                }

                Accessor.CoEmpresa = context.HttpContext.User.Claims.First(x => x.Type == "CoEmpresa").Value.Num();
                Accessor.CoPermiso = context.HttpContext.User.Claims.First(x => x.Type == "CoPermiso").Value.Num();
                Accessor.CoPersona = context.HttpContext.User.Claims.First(x => x.Type == "CoPersona").Value.Num();

                Accessor.CoIngreso = context.HttpContext.User.Claims.First(x => x.Type == "CoIngreso").Value.Num();

                Accessor.NoUsuario = context.HttpContext.User.Claims.First(x => x.Type == "NoUsuario").Value;
                Accessor.FeUtcIssued = long.Parse(context.HttpContext.User.Claims.First(claim => claim.Type == "iat").Value);
                Accessor.FeUtcExpiration = long.Parse(context.HttpContext.User.Claims.First(claim => claim.Type == "exp").Value);
            }
           
            // base.OnActionExecuting(context);


            //GlobalSessionModel SessionModel = Yo.GetCredential();


            //if (SessionModel != null)
            //{


            //    //End Verify Authotization

            //    if (Yo.FindPage(NoArea.Text(), NoControlador.Text(), NoAccion.Text()) == false)
            //    {                                        

            //        if (IsAjaxRequest(context))
            //        {
            //            var data = new
            //            {
            //                success = false,
            //                error = true,
            //                message = EnuCommon.msgAdvertencia("No tiene permiso para acceder a esta pagina")
            //            };
            //            context.Result = new JsonResult(data);

            //        }
            //        else
            //        {
            //            context.Result = new RedirectToRouteResult(new RouteValueDictionary{
            //                            { "controller", "Account" },
            //                            { "action", "NoAcceso" },
            //                            { "area","" }
            //            });

            //        }
            //    }
            //}
            //else
            //{
            //    StringValues Header;
            //    context.HttpContext.Request.Headers.TryGetValue("Authorization", out Header);

            //    if (Header.Count == 0)
            //    {

            //        context.Result = new RedirectToRouteResult(new RouteValueDictionary{
            //        { "controller", "Account" },
            //        { "action", "Logout" },
            //        { "area","" }
            //    });
            //    }


            //}


        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
          
        }
     
    }
 

}
