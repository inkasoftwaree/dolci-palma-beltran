using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Maestro.Controllers.api
{
    [ApiController]
    [Route("Empresa/[controller]")]
    [Produces("application/json")]
    public class ServicioEmpresaApiController : BaseApiController
    {
        private readonly IServicioEmpresaService _servicioService;
        private readonly ILogger<ServicioEmpresaApiController> _logger;
        public ServicioEmpresaApiController(IHttpClientFactory _httpClientFactory
            , IServicioEmpresaService servicioService, ILogger<ServicioEmpresaApiController> logger) : base(_httpClientFactory)
        {
            _servicioService = servicioService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] ServicioEmpresaModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoServicioEmpresa = _servicioService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _servicioService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }

                if (c.Archivo != null)
                {

                    c.Archivo.SetArchivoBlob();

                    _servicioService.UpdateArchivo(c); ;
                }

                return new JsonResult(new
                {
                    data = new ServicioEmpresaModel() { CoEmpresa = c.CoEmpresa, CoServicioEmpresa = c.CoServicioEmpresa, CoEstadoPagina = c.CoEstadoPagina },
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
        public IActionResult UpdateState([FromBody] ServicioEmpresaModel c)
        {
            var result = _servicioService.UpdateState(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se actualizo el registro")
            });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ServicioEmpresaModel c)
        {
            var result = _servicioService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se elimino el registro")
            });
        }

        //******************************//
        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] ServicioEmpresaModel c)
        //{
        //    var resultList = _servicioService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] ServicioEmpresaModel c)
        //{
        //    var result = _servicioService.GetById(c);
        //    return Ok(result);
        //}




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
