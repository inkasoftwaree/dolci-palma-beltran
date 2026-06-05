using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
namespace Boga.Controllers.api
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class BlogMensajeApiController : ControllerBase
    {
        private readonly IBlogMensajeService _blogmensajeService;
        private readonly ILogger<BlogMensajeApiController> _logger;
        public BlogMensajeApiController(IBlogMensajeService blogmensajeService
                                        , ILogger<BlogMensajeApiController> logger)
        {
            _blogmensajeService = blogmensajeService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] BlogMensajeModel c)
        {
            c.CoBlogMensaje = _blogmensajeService.Insert(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

    }
}
