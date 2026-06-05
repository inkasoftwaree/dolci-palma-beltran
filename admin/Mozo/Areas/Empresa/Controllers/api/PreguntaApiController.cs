using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Net.Http;

namespace Mozo.Areas.Empresa.Controllers.api
{
    [ApiController]
    [Route("Empresa/[controller]")]
    [Produces("application/json")]
    public class PreguntaApiController : BaseApiController
    {
        private readonly IPreguntaService _preguntaService;
        private readonly ILogger<PreguntaApiController> _logger;
        public PreguntaApiController(IHttpClientFactory _httpClientFactory
            , IPreguntaService preguntaService, ILogger<PreguntaApiController> logger) : base(_httpClientFactory)
        {
            _preguntaService = preguntaService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] PreguntaModel c)
        //{
        //    var resultList = _preguntaService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] PreguntaModel c)
        //{
        //    var result = _preguntaService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult Graba([FromBody] PreguntaModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoPregunta = _preguntaService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _preguntaService.Update(c);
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
        public IActionResult Delete([FromBody] PreguntaModel c)
        {
            var result = _preguntaService.Delete(c);
            return Ok(result);
        }

    }
}
