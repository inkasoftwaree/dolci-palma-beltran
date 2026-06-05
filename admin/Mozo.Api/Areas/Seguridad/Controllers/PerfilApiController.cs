using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
    [Route("Seguridad/[controller]")]
    public class PerfilApiController : BaseApiController
    {
        public IPerfilService _perfilService;

        public PerfilApiController(IPerfilService c)
        {
            _perfilService = c;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] PerfilModel c)
        {
            c.CoPerfil = _perfilService.Insert(c);
            return Ok(c);       
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] PerfilModel c)
        {
            _perfilService.Update(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] PerfilModel c)
        {
            _perfilService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] PerfilModel c)
        {
            _perfilService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] PerfilModel c)
        {
            IEnumerable<PerfilModel> r = _perfilService.GetAll(c);
            //return PartialView(r.Paginar(c.NuPagina));           
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] PerfilModel c)
        {
            c = _perfilService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] PerfilModel c)//(int CoGrupo)
        {
            IEnumerable<PerfilModel> r = _perfilService.GetAllActivo(c);
            return Ok(r);
        }
    }
}
