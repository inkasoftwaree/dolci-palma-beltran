using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
   
    [Route("Seguridad/[controller]")]
    public class PermisoApiController : BaseApiController
    {
        public IPermisoService _permisoService;
        public IModuloUsuarioService _moduloUsuarioService;
        public PermisoApiController(
            IPermisoService permisoService
            , IModuloUsuarioService moduloUsuarioService
        )
        {
            _permisoService = permisoService;
            _moduloUsuarioService = moduloUsuarioService;
        }
        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] PermisoModel c)
        {
            if (c.NoUsuario.EsNulo()) {return BadRequest2("Ingrese nombre del Usuario"); }
            if (c.NoClave.EsNulo()) { return BadRequest2("Ingrese clave del usuario"); }
            if (c.FeCaduca.EsNulo()) { return BadRequest2("Ingrese fecha de expiración del usuario"); }
            c.CoPermiso = _permisoService.Insert(c);
            return Ok(c);          
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] PermisoModel c)
        {
            if (c.NoUsuario.EsNulo()) { return BadRequest2("Ingrese nombre del Usuario"); }
            if (c.NoClave.EsNulo()) { return BadRequest2("Ingrese clave del usuario"); }
            if (c.FeCaduca.EsNulo()) { return BadRequest2("Ingrese fecha de expiración del usuario"); }
             _permisoService.Update(c);
            return Ok(c);
        }

  
        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] PermisoModel c)
        {
            _permisoService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] PermisoModel c)
        {

            List<PermisoModel> r = _permisoService.GetAll(c).ToList();
            foreach (PermisoModel item in r)
            {
                ModuloUsuarioModel ModuloUsuario = new ModuloUsuarioModel();
                ModuloUsuario.CoEmpresa = item.CoEmpresa;
                ModuloUsuario.CoPersona = item.CoPersona;
                item.ModuloUsuarioCol = _moduloUsuarioService.GetAllPersona(ModuloUsuario).ToList();

            }
           // return PartialView(r.Paginar(c.NuPagina));
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] PermisoModel c)
        {
            c  = _permisoService.GetById(c);
            return Ok(c);
        }

    }
}
