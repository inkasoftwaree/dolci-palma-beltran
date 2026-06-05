using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppSoporte.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Soporte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Soporte.Controllers {

  
    [Route("Soporte/[controller]")]    
    public class EstadisticaApiController : BaseApiController
    {
        private readonly IEstadisticaService _estadisticaService;
        private readonly ILogger<SoporteApiController> _logger;

        public EstadisticaApiController(IEstadisticaService estadisticaService, ILogger<SoporteApiController> logger)
        {
            _estadisticaService = estadisticaService;
            _logger = logger;
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtArea([FromQuery] SoporteModel c)
        {   
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtArea(c);
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtClasificacion([FromQuery] SoporteModel c)
        {           
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtClasificacion(c);
            return Ok(r);
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtDia([FromQuery] SoporteModel c)
        {
           
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtDia(c);
            return Ok(r);
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtDuracion([FromQuery] SoporteModel c)
        {
            
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtDuracion(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtEstado([FromQuery] SoporteModel c)
        {
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtEstado(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtProblema([FromQuery] SoporteModel c)
        {
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtProblema(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllQtTipoSoporte([FromQuery] SoporteModel c)
        {
            
            IEnumerable<SoporteModel> r = _estadisticaService.GetAllQtTipoSoporte(c);
            return Ok(r);
        }
    
    }
}
