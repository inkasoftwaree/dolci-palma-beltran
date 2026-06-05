using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class MovimientoController : BaseController
    {       
        private readonly ILogger<MovimientoController> _logger;
        public MovimientoController(
                IHttpClientFactory _httpClientFactory
               ,ILogger<MovimientoController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }

        public IActionResult Index(MovimientoModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(MovimientoModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
               c = await Async<MovimientoModel>("Boga/MovimientoApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(MovimientoModel c)
        {
            IEnumerable<MovimientoModel> r = await Async<IEnumerable<MovimientoModel>>("Boga/MovimientoApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
