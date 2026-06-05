using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using Mozo.Model.Boga;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class MovimientoEstadoController : BaseController
    {       
        private readonly ILogger<MovimientoEstadoController> _logger;
        public MovimientoEstadoController(
             IHttpClientFactory _httpClientFactory
            , ILogger<MovimientoEstadoController> logger) : base(_httpClientFactory)
        {
            _logger = logger;
        }

        public IActionResult Index(MovimientoEstadoModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(MovimientoEstadoModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                c = await Async<MovimientoEstadoModel>("Boga/MovimientoEstadoApi/GetLast", c);
                c.FeMovimientoEstado = DateTime.Now.ToString("yyyyMMdd");
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c = await Async<MovimientoEstadoModel>("Boga/MovimientoEstadoApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }

            ViewBag.EstadoActualCol = await Maestro_Tipo_GetAllActivo(new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Boga.EstadoExpediente.CoGrupo });

            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(MovimientoEstadoModel c)
        {
            IEnumerable<MovimientoEstadoModel> MovimientoEstadoCol = await Async<IEnumerable<MovimientoEstadoModel>>("Boga/MovimientoEstadoApi/GetAll", c);
            int? CoMovimientoEstado = MovimientoEstadoCol.Max(x => x.CoMovimientoEstado);
            Tuple<IEnumerable<MovimientoEstadoModel>, int?> r = new Tuple<IEnumerable<MovimientoEstadoModel>, int?>(MovimientoEstadoCol, CoMovimientoEstado);
            return PartialView(r);
        }

    }
}
