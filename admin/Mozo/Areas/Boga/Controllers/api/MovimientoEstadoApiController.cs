using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.BlBoga.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Net.Http;

namespace Mozo.Areas.Boga.Controllers.api
{
    [ApiController]
    [Route("Boga/[controller]")]
    [Produces("application/json")]
    public class MovimientoEstadoApiController : BaseApiController
    {
        private readonly IMovimientoEstadoService _movimientoestadoService;
        private readonly ILogger<MovimientoEstadoApiController> _logger;
        public MovimientoEstadoApiController(IHttpClientFactory _httpClientFactory
            , IMovimientoEstadoService movimientoestadoService, ILogger<MovimientoEstadoApiController> logger) : base(_httpClientFactory)
        {
            _movimientoestadoService = movimientoestadoService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] MovimientoEstadoModel c)
        //{
        //    var resultList = _movimientoestadoService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] MovimientoEstadoModel c)
        //{
        //    var result = _movimientoestadoService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] MovimientoEstadoModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoMovimientoEstado = _movimientoestadoService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _movimientoestadoService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                return new JsonResult(new
                {
                    data = c,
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
        public IActionResult Delete([FromBody] MovimientoEstadoModel c)
        {
            _movimientoestadoService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

    }
}
