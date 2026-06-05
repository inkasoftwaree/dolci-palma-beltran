using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text.Json.Serialization;
using Mozo.Model;
using System.Security.Claims;

//[Serializable()]
//public class Option
//{
//    [JsonPropertyName("id")] public string id { get; set; }
//    [JsonPropertyName("text")] public string text { get; set; }

//}

//public class BadRequest2 : ApiResponse
//{
//    public IEnumerable<string> Errors { get; }

//    public BadRequest2(ModelStateDictionary modelState)
//        : base(400)
//    {
//        if (modelState.IsValid)
//        {
//            throw new ArgumentException("El modelo del estado tiene que ser inválido", nameof(modelState));
//        }

//        Errors = modelState.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage).ToArray();
//    }
//}
//public class Ok2 : ApiResponse
//{
//    public object Result { get; }

//    public Ok2(object result)
//        : base(200)
//    {
//        Result = result;
//    }
//}
//public class ApiResponse
//{
//    MensajeModel Mensaje { get; set; }    

//    public ApiResponse(int CoEstado, string NoMensaje = null)
//    {
//        Mensaje.CoEstado = CoEstado;
//        Mensaje.NoMensaje = Mensaje.NoMensaje ?? GetDefaultMessageForStatusCode(CoEstado);
//    }

//    private static string GetDefaultMessageForStatusCode(int CoEstado)
//    {
//        switch (CoEstado)
//        {
//            //HttpStatusCode.Unauthorized
//            case 202: return "Aceptado";
//            case 208: return "Ya informado";
//            case 300: return "Ambiguo";
//            case 502: return "Badgateway";
//            case 400: return "Solicitud incorrecta";
//            case 409: return "Conflicto";
//            case 100: return "Seguir";
//            case 201: return "Creado";
//            case 103: return "EarlyHints";
//            case 417: return "Expectativa fallida";
//            case 424: return "Dependencia fallida";
//            case 403: return "Prohibido";
//            case 302: return "Encontró";
//            case 504: return "GatewayTimeout";
//            case 410: return "Ido";
//            case 505: return "HttpVersionNotSupported";
//            case 226: return "Estoy usado";
//            case 507: return "Espacio insuficiente";
//            case 500: return "Error de servidor interno";
//            case 411: return "Longitud requerida";
//            case 423: return "Bloqueado ";
//            case 508: return "LoopDetected ";
//            case 405: return "Método no permitido ";
//            case 421: return "MisdirectedRequest ";
//            case 301: return "Movido ";
//            case 207: return "MultiStatus ";
//            case 511: return "NetworkAuthenticationRequired ";
//            case 204: return "Sin contenido ";
//            case 203: return "Información no autorizada ";
//            case 406: return "Inaceptable ";
//            case 510: return "No extendido ";
//            case 404: return "Extraviado ";
//            case 501: return "No se ha implementado ";
//            case 304: return "No modificado ";
//            case 200: return "Okay ";
//            case 206: return "PartialContent ";
//            case 402: return "Pago requerido ";
//            case 308: return "Permanente Redirecta";
//            case 412: return "Condición previa Falló";
//            case 428: return "Requisito previo";
//            case 102: return "Procesando";
//            case 407: return "Se requiere autenticación proxy";
//            case 303: return "Método de redireccionamiento";
//            case 416: return "RequestedRangeNotSatisfiable";
//            case 413: return "RequestEntityTooLarge";
//            case 431: return "RequestHeaderFieldsTooLarge";
//            case 408: return "Pide tiempo fuera";
//            case 414: return "RequestUriTooLong";
//            case 205: return "ResetContent";
//            case 503: return "Servicio no disponible";
//            case 101: return "Protocolos de conmutación ";
//            case 307: return "TemporaryRedirect";
//            case 429: return "TooManyRequests";
//            case 401: return "No autorizado";
//            case 451: return "UnavailableForLegalReasons";
//            case 422: return "Entidad no procesable";
//            case 415: return "UnsupportedMediaType";
//            case 306: return "No usado";
//            case 426: return "Se requiere actualización";
//            case 305: return "Usa proxy";
//            case 506: return "VariantAlsoNegocia";
//            default:
//                return null;
//    }
//}
//}


[Authorize]
[ApiController]
[Produces( MediaTypeNames.Application.Json)]
public class BaseApiController : ControllerBase
{
    //public GlobalSessionModel GlobalSessionApi { get; set; }

    


    //new Claim("CoEmpresa" , c.CoEmpresa.Text()),
    //        new Claim("CoPermiso" , c.CoPermiso.Text()),
    //        new Claim("CoPersona" , c.CoPersona.Text()),
    //        new Claim("NoUsuario" , c.NoUsuario.Text()),
    //        new Claim("CoIngreso" , c.CoIngreso.Text())
    public BaseApiController()
    {
        //var userId = HttpContext.User;
        //string StrUsuario = HttpContext.User.Claims.First(x => x.Type == "Usuario").Value.Text();
        //Usuario = StrUsuario.Deserializa<GlobalSession>();

        //Usuario.co
        //var ss = RouteData.DataTokens;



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
        //Claim claim = context.HttpContext.User.Claims.First(x => x.Type == "CoPersona");
        //if (claim != null)
        //{
        //    GlobalSession = new GlobalSessionModel();

     
        
        
        //}


    }

    // var userId =  User




    //[JsonPropertyName("FeIssued")] public long? FeIssued { get; set; }
    //[JsonPropertyName("FeExpiration")] public long? FeExpiration { get; set; }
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


    
    protected NotFoundObjectResult NotFound2(string _msg = "Registro no encontrado")
    {
        return NotFound(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });
    }

    protected BadRequestObjectResult BadRequest2(string _msg)
    {
        return BadRequest(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });        
    }

    //protected BadRequestObjectResult MsgInformacion(string _msg)
    //{
    //    return BadRequest(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Informacion });

    //}


  
}


