using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Web;
//using Newtonsoft.Json;
namespace Boga.helper
{
    public static class Url2
    {
        private static IHttpContextAccessor HttpContextAccessor;
        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            HttpContextAccessor = httpContextAccessor;
        }
        public static string Get(
         //this IUrlHelper url,
         string NoAccion,
         string NoControlador,
         object Parametros)
        {
            //HttpRequest req = HttpContextAccessor.HttpContext.Request;
            //string absoluteUri = string.Concat(
            //            req.Scheme,
            //            "://",
            //            req.Host.ToUriComponent(),
            //            req.PathBase.ToUriComponent(),
            //            "/", NoArea,
            //            "/", NoControlador,
            //            "/", NoAccion
            //           );



            HttpRequest req = HttpContextAccessor.HttpContext.Request;
            string absoluteUri = string.Concat(
                        req.Scheme,
                        "://",
                        req.Host.ToUriComponent(),
                        req.PathBase.ToUriComponent(),
                        "/", NoControlador,
                        "/", NoAccion
                       );



            var properties = from p in Parametros.GetType().GetProperties()
                             where p.GetValue(Parametros, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(Parametros, null).ToString());

            string queryString = String.Join("&", properties.ToArray());

            return string.Concat(absoluteUri, "?", queryString);
        }


        public static string Get(
          //this IUrlHelper url,
          string NoAccion,
          string NoControlador)
        {
            //string scheme = HttpContextAccessor.HttpContext.Request.Scheme;
            HttpRequest req = HttpContextAccessor.HttpContext.Request;
            string absoluteUri = string.Concat(
                        req.Scheme,
                        "://",
                        req.Host.ToUriComponent(),
                        req.PathBase.ToUriComponent(),
                        "/", NoControlador,
                        "/", NoAccion
                       );
            // req.Path.ToUriComponent()
            //req.QueryString.ToUriComponent()
            //return url.Action(actionName, controllerName, routeValues, scheme);
            return absoluteUri;
        }

        public static string Get(
            //this IUrlHelper url,
            string NoAccion,
            string NoControlador,
            string NoArea)
        {
            //string scheme = HttpContextAccessor.HttpContext.Request.Scheme;
            HttpRequest req = HttpContextAccessor.HttpContext.Request;
            string absoluteUri = string.Concat(
                        req.Scheme,
                        "://",
                        req.Host.ToUriComponent(),
                        req.PathBase.ToUriComponent(),
                        "/", NoArea,
                        "/", NoControlador,
                        "/", NoAccion
                       );
            // req.Path.ToUriComponent()
            //req.QueryString.ToUriComponent()
            //return url.Action(actionName, controllerName, routeValues, scheme);
            return absoluteUri;
        }


        public static string Get(
        //this IUrlHelper url,
        string NoAccion,
        string NoControlador,
        string NoArea,
        object Parametros)
        {
            //string scheme = HttpContextAccessor.HttpContext.Request.Scheme;
            HttpRequest req = HttpContextAccessor.HttpContext.Request;
            string absoluteUri = string.Concat(
                        req.Scheme,
                        "://",
                        req.Host.ToUriComponent(),
                        req.PathBase.ToUriComponent(),
                        "/", NoArea,
                        "/", NoControlador,
                        "/", NoAccion
                       );


            // req.Path.ToUriComponent()
            //req.QueryString.ToUriComponent()
            //return url.Action(actionName, controllerName, routeValues, scheme);

            //string output = JsonConvert.SerializeObject(Parametros);
            //dynamic jsonObj = JsonConvert.DeserializeObject(output);

            var properties = from p in Parametros.GetType().GetProperties()
                             where p.GetValue(Parametros, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(Parametros, null).ToString());

            string queryString = String.Join("&", properties.ToArray());

            return string.Concat(absoluteUri, "?", queryString);
        }


    }
}
