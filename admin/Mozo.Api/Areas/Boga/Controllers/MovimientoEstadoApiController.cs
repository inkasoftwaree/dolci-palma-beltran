using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Boga;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Areas.Boga.Controllers
{  
    [Route("Boga/[controller]")]
    public class MovimientoEstadoApiController : BaseApiController
    {
        private readonly IMovimientoEstadoService _movimientoestadoService;
        private readonly ILogger<MovimientoEstadoApiController> _logger;
        public MovimientoEstadoApiController(IMovimientoEstadoService movimientoestadoService, ILogger<MovimientoEstadoApiController> logger)
        {
            _movimientoestadoService = movimientoestadoService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] MovimientoEstadoModel c)
        {
            c.CoMovimientoEstado = _movimientoestadoService.Insert(c);
            return Ok(c);            
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] MovimientoEstadoModel c)
        {
            _movimientoestadoService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] MovimientoEstadoModel c)
        {
            _movimientoestadoService.Delete(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] MovimientoEstadoModel c)
        {
            c = _movimientoestadoService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] MovimientoEstadoModel c)
        {
            IEnumerable<MovimientoEstadoModel> MovimientoEstadoCol = _movimientoestadoService.GetAll(c);
            int? CoMovimientoEstado = MovimientoEstadoCol.Max(x => x.CoMovimientoEstado);
            Tuple<IEnumerable<MovimientoEstadoModel>, int?> r = new Tuple<IEnumerable<MovimientoEstadoModel>, int?>(MovimientoEstadoCol, CoMovimientoEstado);
            return Ok(r);
        }



    }
}
