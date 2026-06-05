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
    public class HorarioApiController : BaseApiController
    {
        private readonly IHorarioService _horarioService;
        private readonly ILogger<HorarioApiController> _logger;
        public HorarioApiController(IHttpClientFactory _httpClientFactory
            , IHorarioService horarioService, ILogger<HorarioApiController> logger) : base(_httpClientFactory)
        {
            _horarioService = horarioService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] HorarioModel c)
        //{
        //    var resultList = _horarioService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] HorarioModel c)
        //{
        //    var result = _horarioService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult Graba([FromBody] HorarioModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoHorario = _horarioService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _horarioService.Update(c);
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
        public IActionResult Delete([FromBody] HorarioModel c)
        {
            var result = _horarioService.Delete(c);
            return Ok(result);
        }

    }
}
