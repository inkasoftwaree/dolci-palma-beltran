using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Global;
using System.Threading.Tasks;

namespace Boga.Controllers.api
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class ServicioEmpresaApiController : ControllerBase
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
        public IActionResult GetAll([FromBody] ServicioEmpresaModel c)
        {
            var resultList = _servicioService.GetAll(c);
            return Ok(resultList);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult GetById([FromBody] ServicioEmpresaModel c)
        {
            var result = _servicioService.GetById(c);
            return Ok(result);
        }





        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] ServicioEmpresaModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _servicioService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }


    }
}
