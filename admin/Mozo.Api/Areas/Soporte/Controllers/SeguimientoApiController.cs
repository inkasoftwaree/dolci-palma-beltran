using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppSoporte.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Soporte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Soporte.Controllers {

  
    [Route("Soporte/[controller]")]  
    public class SeguimientoApiController : BaseApiController
    {
        private readonly ISeguimientoService _seguimientoService;
        private readonly ILogger<SeguimientoApiController> _logger;

        public SeguimientoApiController(ISeguimientoService seguimientoService, ILogger<SeguimientoApiController> logger)
        {
            _seguimientoService = seguimientoService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] SeguimientoModel c)
        {           
            c.CoSeguimiento = _seguimientoService.Insert(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _seguimientoService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] SeguimientoModel c)
        {
             _seguimientoService.Update(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _seguimientoService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] SeguimientoModel c)
        {
            _seguimientoService.Delete(c);
            return Ok(c);
           
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByIdArchivo([FromQuery] SeguimientoModel c)
        {
            ArchivoModel Archivo = _seguimientoService.GetByIdArchivo(c);
            if (c == null)
                return NotFound2();

            return new JsonResult(new
            {
                file = File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime(), Archivo.NoArchivoConExtension)
            });
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] SeguimientoModel c)
        {
            IEnumerable<SeguimientoModel> r = _seguimientoService.GetAll(c);         
            return Ok(r);

        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] SeguimientoModel c)
        //public IActionResult GetById(SeguimientoModel c)
        {
            c = _seguimientoService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


    }
}
