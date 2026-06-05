using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class ParametrosController : BaseController
    {
        private readonly IMemoryCache _cache;
        public ParametrosController(IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory){ _cache = cache; }
        public async Task<IActionResult> Index(ParametroModel c)
        {
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            return View(c);
        }

        public async Task<IActionResult> GetAll(ParametroModel c)
        {
            IEnumerable<ParametroModel> r = await ListAsync<IEnumerable<ParametroModel>>("Maestro/ParametroApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));

        }

        public async Task<IActionResult> GetById(ParametroModel c)
        {
            c = await OneAsync<ParametroModel>("Maestro/ParametroApi/GetById", c);           
            return PartialView(c);

        }

    }
}