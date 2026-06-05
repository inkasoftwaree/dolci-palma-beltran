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
    public class BlogMensajeApiController : BaseApiController
    {
        private readonly IBlogMensajeService _blogmensajeService;
        private readonly ILogger<BlogMensajeApiController> _logger;
        public BlogMensajeApiController(IHttpClientFactory _httpClientFactory
            , IBlogMensajeService blogmensajeService, ILogger<BlogMensajeApiController> logger) : base(_httpClientFactory)
        {
            _blogmensajeService = blogmensajeService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] BlogMensajeModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoBlogMensaje = _blogmensajeService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _blogmensajeService.Update(c);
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
        public IActionResult Update([FromBody] BlogMensajeModel c)
        {
            var result = _blogmensajeService.Update(c);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] BlogMensajeModel c)
        {
            var result = _blogmensajeService.Delete(c);
            return Ok(result);
        }

        //******************************//
        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] BlogMensajeModel c)
        //{
        //    var resultList = _blogmensajeService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] BlogMensajeModel c)
        //{
        //    var result = _blogmensajeService.GetById(c);
        //    return Ok(result);
        //}

    }
}
