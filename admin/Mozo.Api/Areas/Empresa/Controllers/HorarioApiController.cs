using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Areas.Empresa.Controllers
{
    [Route("Empresa/[controller]")]
    public class HorarioApiController : BaseApiController
    {
        private readonly IHorarioService _horarioService;
        private readonly ILogger<HorarioApiController> _logger;
        public HorarioApiController(IHorarioService horarioService, ILogger<HorarioApiController> logger)
        {
            _horarioService = horarioService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] HorarioModel c)
        {
            c.CoHorario = _horarioService.Insert(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] HorarioModel c)
        {
             _horarioService.Update(c);
            return Ok(c);
        }



        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] HorarioModel c)
        {
            var result = _horarioService.Delete(c);
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] HorarioModel c)
        {
            c = _horarioService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);          
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] HorarioModel c)
        {
            IEnumerable<HorarioModel> r = _horarioService.GetAll(c);
            r = r.OrderBy(s => s.CoDia);//.ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            //return PartialView(r.Paginar(c.NuPagina));
            return Ok(c);
        }

    }
}
