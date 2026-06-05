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
    public class BandejaEntradaApiController : ControllerBase
    {
        private readonly IBandejaEntradaService _bandejaentradaService;
        private readonly ILogger<BandejaEntradaApiController> _logger;
        public BandejaEntradaApiController(IBandejaEntradaService bandejaentradaService, ILogger<BandejaEntradaApiController> logger)
        {
            _bandejaentradaService = bandejaentradaService;
            _logger = logger;
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] BandejaEntradaModel c)
        {
            c.CoEmpresa = Yoo.CoEmpresa;
            c.NoAsunto = "Consulta externa";
            c.CoBandejaEntrada = _bandejaentradaService.Insert(c);
            return new JsonResult(new
            {
                //data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }



    }
}
