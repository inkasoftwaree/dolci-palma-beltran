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
    public class ExpedienteApiController : BaseApiController
    {
        private readonly IExpedienteService _expedienteService;
        private readonly IMovimientoEstadoService _movimientoEstadoService;
        private readonly ILogger<ExpedienteApiController> _logger;
        public ExpedienteApiController(
            IHttpClientFactory _httpClientFactory
            ,
            IExpedienteService expedienteService
            , IMovimientoEstadoService movimientoEstadoService
            , ILogger<ExpedienteApiController> logger):base(_httpClientFactory)
        {
            _expedienteService = expedienteService;
            _movimientoEstadoService = movimientoEstadoService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] ExpedienteModel c)
        //{
        //    var resultList = _expedienteService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] ExpedienteModel c)
        //{
        //    var result = _expedienteService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] ExpedienteModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoExpediente = _expedienteService.Insert(c);
                    //                   [USP_MOVIMIENTOESTADO_INSERT](
                    //   @CoEmpresa INT,
                    //   @CoExpediente INT,
                    //   @CoMovimientoEstado INT,
                    //   @CoEstadoAnterior INT,
                    //   @CoEstadoActual INT,
                    //   @FeMovimientoEstado CHAR(8),
                    //@CoUsuCre INT

                    _movimientoEstadoService.Insert(new MovimientoEstadoModel()
                    {
                        CoEmpresa = c.CoEmpresa,
                        CoExpediente = c.CoExpediente,
                        CoEstadoAnterior = -1,
                        CoEstadoActual = 1,
                        FeMovimientoEstado = c.FeExpediente
                    });


                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _expedienteService.Update(c);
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
        public IActionResult Delete([FromBody] ExpedienteModel c)
        {
            _expedienteService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateResponsable([FromBody] ExpedienteModel c)
        {
            _expedienteService.UpdateResponsable(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });

        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] ExpedienteModel c)
        {
            _expedienteService.UpdateState(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });

        }


    }
}
