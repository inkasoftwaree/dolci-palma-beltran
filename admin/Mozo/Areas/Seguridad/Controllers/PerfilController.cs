using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class PerfilController : BaseController
    {
        private readonly IMemoryCache _cache;
        public PerfilController(
                 IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }

        public async Task<IActionResult> Index(PerfilModel c)
        {
            ViewBag.ModuloCol = await Seguridad_Modulo_GetAllActivoSinArea(_cache);
            return View(c);
        }

        public async Task<IActionResult> GetAll(PerfilModel c)
        {
            IEnumerable<PerfilModel> r = await ListAsync<IEnumerable<PerfilModel>>("Seguridad/PerfilApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));

        }

        public async Task<IActionResult> GetById(PerfilModel c)
        {
            c = await OneAsync<PerfilModel>("Seguridad/PerfilApi/GetById", c);

            ModuloModel Modulo = await OneAsync<ModuloModel>("Seguridad/ModuloApi/GetById", new ModuloModel() { CoModulo = c.CoModulo });
            if (Modulo != null)
            {
                c.NoModulo = Modulo.NoModulo;
            }
            return PartialView(c);

        }

    }
}