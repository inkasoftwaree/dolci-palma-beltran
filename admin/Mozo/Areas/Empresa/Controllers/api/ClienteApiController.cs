using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers.api
{
    [ApiController]
    [Route("Empresa/[controller]")]
    [Produces("application/json")]
    public class ClienteApiController : BaseApiController
    {
        private readonly IClienteService _clienteService;
        private readonly ILogger<ClienteApiController> _logger;
        public ClienteApiController(IHttpClientFactory _httpClientFactory
            , IClienteService clienteService, ILogger<ClienteApiController> logger) : base(_httpClientFactory)
        {
            _clienteService = clienteService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] ClienteModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoCliente = _clienteService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _clienteService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }


                if (c.Archivo != null)
                {
                    //c.Archivo.CoEmpresa = c.CoEmpresa;
                    //c.Archivo.CoPersona = c.CoPersona;

                    //c.Archivo .EnviarA = EnuCommon.CoEnviarA.BaseDatos;
                    //c.Archivo.CoTipoArchivo = Enu.Maestro.CoGrupo.Maestros.CoFormatoArchivo.Empresa_Logo;
                    c.Archivo.SetArchivoBlob();

                    _clienteService.UpdateArchivo(c); ;
                }

                return new JsonResult(new
                {
                    data = new ClienteModel() { CoEmpresa = c.CoEmpresa, CoCliente = c.CoCliente, CoEstadoPagina = c.CoEstadoPagina },
                    success = true,
                    message = EnuCommon.msgExito("Se grabo el registro")
                });
            }
            else
            {
                return new JsonResult(new
                {
                    data = c,
                    success = false,
                    Message = Mensajee()
                });
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ClienteModel c)
        {
            var result = _clienteService.UpdateState(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ClienteModel c)
        {
            var result = _clienteService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

        //******************************//
        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] ClienteModel c)
        //{
        //    var resultList = _clienteService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] ClienteModel c)
        //{
        //    var result = _clienteService.GetById(c);
        //    return Ok(result);
        //}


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

