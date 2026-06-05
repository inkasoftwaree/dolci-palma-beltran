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
    public class ParteApiController : BaseApiController
    {
        private readonly IParteService _parteService;
        private readonly ILogger<ParteApiController> _logger;
        public ParteApiController(IHttpClientFactory _httpClientFactory
            , IParteService parteService, ILogger<ParteApiController> logger) : base(_httpClientFactory)
        {
            _parteService = parteService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] ParteModel c)
        //{
        //    var resultList = _parteService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] ParteModel c)
        //{
        //    var result = _parteService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] ParteModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoParte = _parteService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _parteService.Update(c);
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
        public IActionResult Delete([FromBody] ParteModel c)
        {
            _parteService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

    }
}
