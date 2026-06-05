using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.BlSeguridad.Model;
using Mozo.Comun.Helper.util;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper;
using Mozo.Comun.Helper.Model;
using Mozo.Comun.Helper.Global;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mozo.Servicio.Controllers
{ [Authorize]
    [ApiController]
    [Route("Seguridad/[controller]")]
    public class AccountController : ControllerBase
    {
        public _IPermisoService _permisoService;
        public _IModuloUsuarioService _moduloUsuarioService;
        private const int CoEmpresa = 1; // Colocar un select para seleccionar la empresa
        public AccountController(_IPermisoService permisoService, _IModuloUsuarioService moduloUsuarioService)
        {
            _permisoService = permisoService;
            _moduloUsuarioService = moduloUsuarioService;
        }

        public static int ContadorLogeo = 0;

        [AllowAnonymous]
        [HttpPost]
        [Route("[action]")]
        public IActionResult Login([FromBody]  PermisoModel c)
        {      
           
            //AsignaParametro AsignaParametro = new AsignaParametro();

            if (ContadorLogeo == 3 || ContadorLogeo == 4)
            {
                //if (c.NoCapcha != HttpContext.Session.SesionGet<string>(""))
                    if (c.NoCapcha != c.NoCapchaSistema)
                    {
                    ContadorLogeo++;
                    return StatusCode(108, new MensajeModel() { NoMensaje = "Codigo Captcha Errado", CoTipoMensaje= EnuCommon.CoTipoMensaje.Advertencia });
                }

            }

            //c.NoUsuario = Cripto.Decripta(c.NoUsuario, Glo.WebConfig.Parametro.Key());
            //c.NoClave = Cripto.Decripta(c.NoClave, Glo.WebConfig.Parametro.Key());
          

            c.CoEmpresa = CoEmpresa;
           c = _permisoService._GetById(c);

            if (c != null)
            {
                if (c.FeCaduca.EsNumero())
                {
                    if (c.FeCaduca.Num() < DateTime.Now.ToString("yyyyMMdd").Num())
                    {
                        return StatusCode(108, new MensajeModel() { NoMensaje = "Usuario Caduco", CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });                      
                    }
                }
                else
                {
                    return StatusCode(108, new MensajeModel() { NoMensaje = "Fecha de caducidad del usuario incorrecta", CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });                
                }
                string token = TokenUtilitario.GenerateTokenJwt(c);
                return Ok(token);

            }
            else
            {
                ContadorLogeo++;
                if (ContadorLogeo > 4)
                {
                    return StatusCode(400, new MensajeModel() { NoMensaje = "Bloqueo de usuario", CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });
                }
                else
                {
                    return StatusCode(400, new MensajeModel() { NoMensaje = "Usuario y/o Password incorrectos", CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia });
                }

            }
           
        }

        [HttpPost]
        [Route("ObtenerCaptcha")]
        public IActionResult GetCaptchaImage()
        {
            int width = 200;
            int height = 60;
            var captchaCode = Captcha.GenerateCaptchaCode();

            var result = Captcha.GenerateCaptchaImage(width, height, captchaCode);

            HttpContext.Session.SetString("CaptchaCode", result.CaptchaCode);

            Stream s = new MemoryStream(result.CaptchaByteData);

            return new FileStreamResult(s, "image/png");
        }

    }
}
