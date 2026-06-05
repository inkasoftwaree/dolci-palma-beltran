using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
    
    [Route("Seguridad/[controller]")]   
    public class ModuloApiController : BaseApiController
    {
        public IModuloService _moduloService;

        public ModuloApiController(IModuloService c)
        {
            _moduloService = c;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ModuloModel c)
        {
            c.CoModulo = _moduloService.Insert(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ModuloModel c)
        {
             _moduloService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ModuloModel c)
        {

            _moduloService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ModuloModel c)
        {
            _moduloService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ModuloModel c)
        {
            c = _moduloService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ModuloModel c)
        {
            IEnumerable<ModuloModel> r = _moduloService.GetAll();
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo()
        {
            IEnumerable<ModuloModel> r = _moduloService.GetAllActivo();
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivoSinArea()
        {
            IEnumerable<ModuloModel> r = _moduloService.GetAllActivoSinArea();
            return Ok(r);
        }


    }
}
