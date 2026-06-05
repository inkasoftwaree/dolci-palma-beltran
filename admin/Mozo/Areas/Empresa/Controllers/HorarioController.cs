using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Empresa;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class HorarioController : BaseController
    {
        private readonly ILogger<HorarioController> _logger;
        private readonly IMemoryCache _cache;
        public HorarioController(
             IHttpClientFactory _httpClientFactory
            , ILogger<HorarioController> logger,
             IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
            _logger = logger;
        }

        public IActionResult Index(HorarioModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(HorarioModel c)
        {
            c = await OneAsync<HorarioModel>("Empresa/HorarioApi/GetById", c);           
            c.CoTabEmpresa = EnuEmpresa.CoTabEmpresa.Horario;
            ViewBag.DiaCol = await Maestro_TipoGeneral_GetAllActivo(_cache, new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.DiaSemana });
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(HorarioModel c)
        {
            IEnumerable<HorarioModel> r = await ListAsync<IEnumerable<HorarioModel>>("Empresa/HorarioApi/GetAll", c);
            r = r.OrderBy(s => s.CoDia);//.ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
