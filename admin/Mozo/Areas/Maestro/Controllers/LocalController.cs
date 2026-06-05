using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class LocalController : BaseController
    {
        private readonly IMemoryCache _cache;
        public LocalController(
             IHttpClientFactory _httpClientFactory
             , IMemoryCache cache) : base(_httpClientFactory)
        { _cache = cache; }

        public async Task<IActionResult> Index(LocalModel c)
        {
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            return View(c);
        }

        //async Task<IActionResult>
        public async Task<IActionResult> GetAll(LocalModel c)
        {
            IEnumerable<LocalModel> r = await ListAsync<IEnumerable<LocalModel>>("Maestro/LocalApi/GetAll" , c);// _localService.GetAll(c);
            return PartialView(r.Paging(c.PageIndex));
        }

        public async Task<IActionResult> GetById(LocalModel c)
        {
            c = await OneAsync<LocalModel>("Maestro/LocalApi/GetById", c);
          
            ViewBag.DepartamentoCol = await Maestro_Ubigeo_GetAllDepartamento(_cache);
            ViewBag.ProvinciaCol = await Maestro_Ubigeo_GetAllProvincia(_cache,new UbigeoModel() { CoDepartamento = c.CoDepartamento });
            ViewBag.DistritoCol = await Maestro_Ubigeo_GetAllDistrito(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento, CoProvincia = c.CoProvincia });

            return PartialView(c);
        }

    }
}