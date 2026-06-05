using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Empresa;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Api.Areas.Maestro.Controllers
{   
    [Route("Empresa/[controller]")]
    public class ServicioEmpresaApiController : BaseApiController
    {
        private readonly IServicioEmpresaService _servicioService;
        private readonly ILogger<ServicioEmpresaApiController> _logger;
        public ServicioEmpresaApiController(IServicioEmpresaService servicioService, ILogger<ServicioEmpresaApiController> logger)
        {
            _servicioService = servicioService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ServicioEmpresaModel c)
        {
            c.CoServicioEmpresa = _servicioService.Insert(c);
            return Ok(new ServicioEmpresaModel() { CoEmpresa = c.CoEmpresa, CoServicioEmpresa = c.CoServicioEmpresa, CoEstadoPagina = c.CoEstadoPagina });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ServicioEmpresaModel c)
        {
             _servicioService.Update(c);
            return Ok(c);     
        }



        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateArchivo([FromBody] ServicioEmpresaModel c)
        {
            c.Archivo.SetArchivoBlob();
            _servicioService.UpdateArchivo(c);
            return Ok(c);       
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ServicioEmpresaModel c)
        {
            _servicioService.UpdateState(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ServicioEmpresaModel c)
        {
            _servicioService.Delete(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ServicioEmpresaModel c)
        {
            c = _servicioService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);          
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ServicioEmpresaModel c)
        {
            IEnumerable<ServicioEmpresaModel> r = _servicioService.GetAll(c);
            //return PartialView(r.Paginar(c.NuPagina));
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] ServicioEmpresaModel c)
        {
            ArchivoModel Archivo = _servicioService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }

    }
}
