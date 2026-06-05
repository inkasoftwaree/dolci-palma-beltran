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
    public class ReporteApiController : BaseApiController
    {
        private readonly IReporteService _reporteService;
        private readonly ILogger<SoporteApiController> _logger;

        public ReporteApiController(IReporteService reporteService, ILogger<SoporteApiController> logger)
        {
            _reporteService = reporteService;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllXls([FromQuery]  SoporteModel c)
        {      

            IEnumerable<SoporteModel> r = _reporteService.GetAllXls(c);
            return Ok(r);
           
        }




    }
}
