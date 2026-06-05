using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Maestro.Controllers
{
   
    [Route("Maestro/[controller]")]
    public class ParametroApiController : BaseApiController
    {
        public IParametroService _parametroService;

        public ParametroApiController(IParametroService c)
        {
            _parametroService = c;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ParametroModel c)
        {
            _parametroService.Update(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ParametroModel c)
        {
            IEnumerable<ParametroModel> r = _parametroService.GetAll(c);
            return Ok(r);

        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ParametroModel c)
        {
            c = _parametroService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


    }
}
