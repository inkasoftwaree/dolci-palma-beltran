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
    public class ClienteApiController : ControllerBase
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
        public IActionResult GetAll([FromBody] ClienteModel c)
        {
            var resultList = _clienteService.GetAll(c);
            return Ok(resultList);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult GetById([FromBody] ClienteModel c)
        {
            var result = _clienteService.GetById(c);
            return Ok(result);
        }




        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] ClienteModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _clienteService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }



    }
}

