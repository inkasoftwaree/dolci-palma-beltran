using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Model.Boga;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Boga.Controllers
{    
    [Route("Boga/[controller]")]
    public class MovimientoApiController : BaseApiController
    {
        private readonly IMovimientoService _movimientoService;
        private readonly ILogger<MovimientoApiController> _logger;
        public MovimientoApiController(IMovimientoService movimientoService, ILogger<MovimientoApiController> logger)
        {
            _movimientoService = movimientoService;
            _logger = logger;
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] MovimientoModel c)
        {
            c = _movimientoService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] MovimientoModel c)
        {
            IEnumerable<MovimientoModel> r = _movimientoService.GetAll(c);
            return Ok(r);
            //return PartialView(r.Paginar(c.NuPagina));
        }

      


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] MovimientoModel c)
        {
           c.CoMovimiento  = _movimientoService.Insert(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] MovimientoModel c)
        {
            _movimientoService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] MovimientoModel c)
        {
            _movimientoService.Delete(c);
            return Ok(c);
        }

    }
}
