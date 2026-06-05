using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Seguridad.Controllers
{   
    [Route("Seguridad/[controller]")]
    public class ModuloUsuarioApiController : BaseApiController
    {
        public IModuloUsuarioService _moduloUsuarioService;
        public ModuloUsuarioApiController(IModuloUsuarioService moduloUsuarioService)
        {
            _moduloUsuarioService = moduloUsuarioService;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ModuloUsuarioModel c)
        {
            c.CoModuloUsuario = _moduloUsuarioService.Insert(c);
            return Ok(c);          
        }



        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ModuloUsuarioModel c)
        {
            _moduloUsuarioService.Update(c);
            return Ok(c);   
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateConfiguracion([FromBody] ModuloUsuarioModel c)
        {
            c.TxConfiguracion = c.Serializa();
            _moduloUsuarioService.UpdateConfiguracion(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ModuloUsuarioModel c)
        {
            _moduloUsuarioService.Delete(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ModuloUsuarioModel c)
        {
            c = _moduloUsuarioService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllPersona([FromQuery] ModuloUsuarioModel c)
        {
            IEnumerable<ModuloUsuarioModel> r = _moduloUsuarioService.GetAllPersona(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllModulo([FromQuery] ModuloUsuarioModel c)
        {
            IEnumerable<ModuloUsuarioModel> r = _moduloUsuarioService.GetAllModulo(c);
            return Ok(r);
        }
    }
}
