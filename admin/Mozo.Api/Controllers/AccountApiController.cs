using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Mozo.Api.Filter;
using Mozo.Api.Helper;
using Mozo.AppMaestro.Interface.Service;
using Mozo.AppLogin.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.SignalR.Protocol;

namespace Mozo.Api.Controllers
{
    
   
    [Route("[controller]")]
    public class AccountApiController : BaseApiController
    {  
        public IParametroService _parametroService;
        public IPermisoService _permisoService;
        public IModuloUsuarioService _moduloUsuarioService;

        public IIngresoService _ingresoService;

        public AccountApiController(
            IParametroService parametroService
          , IPermisoService permisoService
          , IModuloUsuarioService moduloUsuarioService
             , IIngresoService ingresoService
        )
        {
            _parametroService = parametroService;
            _permisoService = permisoService;
            _moduloUsuarioService = moduloUsuarioService;
            _ingresoService = ingresoService;

        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> CloseToken()
        {
            //GlobalSessionModel Session = UtilityJwt.GetUsuario(Token);
            //if (Session == null)
            //{
            //    return MsgAdvertencia("Token incorreto");

            //}
                   
            _ingresoService.UpdateCloseToken(new IngresoModel()
            {
                CoEmpresa = Accessor.CoEmpresa,
                CoIngreso = Accessor.CoIngreso,
                FeUtcSalida = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        });
            return Ok("Se cerro el token");
        }


        //[AllowAnonymous]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> RevokeToken()
        {
            //GlobalSessionModel Session = UtilityJwt.GetUsuario(Token);
            //if (Session == null)
            //{
            //    return MsgAdvertencia("Token incorreto");

            //}
            _ingresoService.UpdateRevokeToken(new IngresoModel() {
                        CoEmpresa = Accessor.CoEmpresa, 
                        CoPersona = Accessor.CoPersona
            });
            return Ok("Se revoco el token");
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("[action]")]
        public ActionResult<GlobalTokenModel> RenewToken([FromBody] GlobalTokenModel c)
        {

            PermisoModel Permiso = UtilityJwt.GetUsuario(c);
            if (Permiso != null)
            {
                IngresoModel Ingreso = _ingresoService.GetByIdActive(new IngresoModel() { CoEmpresa = Permiso.CoEmpresa, CoIngreso = Permiso.CoIngreso });
                if (c.NoRefreshToken != Ingreso.NoRefreshToken)
                {
                    return BadRequest2("Token no coincide");
                }
                GlobalTokenModel GlobalToken = UtilityJwt.GenerateToken(new PermisoModel()
                {
                    CoEmpresa = Permiso.CoEmpresa,
                    CoPermiso = Permiso.CoPermiso,
                    CoPersona = Permiso.CoPersona,
                    NoUsuario = Permiso.NoUsuario,
                    CoIngreso = Permiso.CoIngreso,
                });

                _ingresoService.UpdateReNewToken(new IngresoModel() { CoEmpresa = Permiso.CoEmpresa, CoIngreso = Permiso.CoIngreso, NoRefreshToken = GlobalToken.NoRefreshToken });

                return Ok(GlobalToken);
            }
            else
            {
                return BadRequest("Token incorrecto");
            }

            

                   
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("[action]")]
        public ActionResult<GlobalTokenModel> GetToken([FromQuery] PermisoModel c)
        {  
            if (c.NoUsuario.EsNulo() || c.NoClave.EsNulo())
            {
                //return StatusCode(500, new MensajeModel() { NoMensaje = "Ingrese datos del usuario." });
                return BadRequest2("Ingrese datos del usuario");
            }

            //if (Request.Form["TXCAPCHA"].EsNulo()) { msgAdvertencia("Ingrese el codigo de la imagen"); } else
            //{
            //    if (Session[EnuCommon.VariableGlobalCapcha].Text() != c.TXCAPCHA)
            //    {
            //        msgAdvertencia("Codigo de la imagen incorrecto.");
            //    }
            //}

            PermisoModel Permiso = _permisoService.GetByUser(c);
            if (Permiso != null)
            {

                if (Permiso.FeCaduca.EsNumero())
                {
                    if (Permiso.FeCaduca.Num() < DateTime.Now.ToString("yyyyMMdd").Num())
                    {
                        return BadRequest2("Usuario Caduco");
                    }
                }
                else
                {
                    return BadRequest2("Fecha de caducidad del usuario incorrecta.");
                }

            }
            else
            {
               
               return NotFound2("Usuario o Clave Incorrecto.");
               
            }
           
          
            if (Permiso != null)
            {
                GlobalTokenModel GlobalToken = UtilityJwt.GenerateToken(Permiso);
                if (c.FlRegistraIngreso == 1)
                {
                    IngresoModel Ingreso = new IngresoModel()
                    {
                        CoEmpresa = Permiso.CoEmpresa,                      
                        CoIngreso = Permiso.CoIngreso,
                        NoRefreshToken = GlobalToken.NoRefreshToken, 
                        FeUtcIngreso = GlobalToken.FeUtcIssued,
                        NoIp = IpAddress()
                    };

                    _ingresoService.Update(Ingreso);
                }

                return Ok(GlobalToken);

            }
            else
            {
                return NotFound("Usuario incorrecto.");
                //return MsgAdvertencia("Usuario incorrecto.");
            }
           
        }
       

        [HttpGet]
        [Route("[action]")]
        public ActionResult<GlobalSessionModel> GetById()
        {
            PermisoModel Permiso = _permisoService.GetById(new PermisoModel() { CoEmpresa = Accessor.CoEmpresa, CoPermiso = Accessor.CoPermiso  });
            if (Permiso != null)
            {
                return Ok(new GlobalSessionModel()
                {
                    CoEmpresa = Permiso.CoEmpresa,
                    CoPermiso = Permiso.CoPermiso,
                    CoPersona = Permiso.CoPersona,

                    NoPersona = Permiso.NoPersona,
                    NoApellidoP = Permiso.NoApellidoP,
                    NoApellidoM = Permiso.NoApellidoM,
                    NoUsuario = Permiso.NoUsuario,
                    //FeCaduca = c.FeCaduca,
                    NoCelular = Permiso.NoCelular,
                    NoTelefono = Permiso.NoTelefono,
                    //NoTelefono = c.NoTelefono,
                    NoCorreo = Permiso.NoCorreo,
                    NoCorreoClave = Permiso.NoCorreoClave

                });
            }
            else
            {
                return NotFound("Usuario no encontrado.");
            }
        }

           
        
       


        private string IpAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"];
            else
                return HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            //var remoteIpAddress = request.HttpContext.Connection.RemoteIpAddress;
        }


    }

  

}