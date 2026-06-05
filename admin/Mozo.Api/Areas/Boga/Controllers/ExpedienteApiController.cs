using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Boga;
using System;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Boga.Controllers
{
  
    [Route("Boga/[controller]")]
    public class ExpedienteApiController : BaseApiController
    {
        private readonly IExpedienteService _expedienteService;
        private readonly IMovimientoEstadoService _movimientoEstadoService;
        private readonly ILogger<ExpedienteApiController> _logger;
        public ExpedienteApiController(IExpedienteService expedienteService
            , IMovimientoEstadoService movimientoEstadoService
            , ILogger<ExpedienteApiController> logger)
        {
            _expedienteService = expedienteService;
            _movimientoEstadoService = movimientoEstadoService;
            _logger = logger;
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ExpedienteModel c)
        {
            c.CoExpediente = _expedienteService.Insert(c);
            _movimientoEstadoService.Insert(new MovimientoEstadoModel()
            {
                CoEmpresa = c.CoEmpresa,
                CoExpediente = c.CoExpediente,
                CoEstadoAnterior = -1,
                CoEstadoActual = 1,
                FeMovimientoEstado = c.FeExpediente
            });
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ExpedienteModel c)
        {
            _expedienteService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ExpedienteModel c)
        {
            _expedienteService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateResponsable([FromBody] ExpedienteModel c)
        {
            _expedienteService.UpdateResponsable(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ExpedienteModel c)
        {
            _expedienteService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ExpedienteModel c)
        {
            IEnumerable<ExpedienteModel> r = _expedienteService.GetAll(c);
            return Ok(r);
            //return new JsonResult(new
            //{
            //    data = r.Paginar(c.NuPagina),
            //    success = true
            //});
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByResponsable([FromQuery] ExpedienteModel c)
        {
            c = _expedienteService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ExpedienteModel c)
        {
            c = _expedienteService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByIdHead([FromQuery] ExpedienteModel c)
        {
            c = _expedienteService.GetByIdHead(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


    }
}
