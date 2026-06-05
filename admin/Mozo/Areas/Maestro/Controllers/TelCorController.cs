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
    public class TelCorController : BaseController
    {
        private readonly IMemoryCache _cache;
        public TelCorController(
            IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }

        public IActionResult Index(TelCorModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(TelCorModel c)
        {
            IEnumerable<TelCorModel> r = await ListAsync<IEnumerable<TelCorModel>>("Maestro/TelCorApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

        public async Task<IActionResult> ItemTelCor(TelCorModel c)
        {
            TipoModel Tipo = await OneAsync<TipoModel>("Maestro/TipoApi/GetById", new TipoModel() { CoTipo = c.CoTipoTelCor, CoGrupo = EnuTipo.Maestro.Telefono.CoGrupo });
            if (Tipo != null)
            {
                c.NoTipoTelCor = Tipo.NoTipo;
            }

            return PartialView(c);
        }


        public async Task<IActionResult> GetById(TelCorModel c)
        {
            c = await OneAsync<TelCorModel>("Maestro/TelCorApi/GetById", c);
            //TipoModel Tipo = _tipoService.GetById(new TipoModel() { CoTipo = c.CoTipoTelCor, CoGrupo = Enu.Maestro.CoGrupo.Maestros.TelefonoCorreo });
            //if (Tipo != null)
            //{
            //    c.NoTipoTelCor = Tipo.NoTipo;
            //}

            ViewBag.TipoTelCorCol = await Maestro_Tipo_GetAllActivo(_cache, new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Maestro.Telefono.CoGrupo });

            return PartialView(c);

        }

    }
}