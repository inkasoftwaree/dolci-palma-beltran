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

namespace Mozo.Api.Areas.Empresa.Controllers
{   
    [Route("Empresa/[controller]")]
    public class ClienteApiController : BaseApiController
    {
        private readonly IClienteService _clienteService;
        private readonly ILogger<ClienteApiController> _logger;
        public ClienteApiController(IClienteService clienteService, ILogger<ClienteApiController> logger)
        {
            _clienteService = clienteService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ClienteModel c)
        {
            c.CoCliente = _clienteService.Insert(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ClienteModel c)
        {
            _clienteService.Update(c);
            return Ok(c);        
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateArchivo([FromBody] ClienteModel c)
        {
            c.Archivo.SetArchivoBlob();
            _clienteService.UpdateArchivo(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ClienteModel c)
        {
            int result = _clienteService.UpdateState(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ClienteModel c)
        {
            var result = _clienteService.Delete(c);
            return Ok(c);
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ClienteModel c)
        {
            c = _clienteService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);           
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ClienteModel c)
        {
            IEnumerable<ClienteModel> r = _clienteService.GetAll(c);
            //return PartialView(r.Paginar(c.NuPagina));
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] ClienteModel c)
        {
            ArchivoModel Archivo = _clienteService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }


    }
}

