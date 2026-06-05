using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class PaginaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public PaginaController(
                IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        //public IActionResult Gets(PaginaModel c)
        //{

        //    IEnumerable<PaginaModel> r = _paginaService.GetAll(c);
        //        if (ModelState.IsValid)
        //        {
        //            return PartialView(r.Paginar(c.NuPagina));
        //        }
        //        else
        //        {
        //            return PartialView("_Mensaje");
        //        }

        //}

        public async Task<IActionResult> GetById(PaginaModel c)
        {
            c = await OneAsync<PaginaModel>("Seguridad/PaginaApi/GetById", c);
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                ModuloModel Modulo = await OneAsync<ModuloModel>("Seguridad/ModuloApi/GetById", new ModuloModel() { CoModulo = c.CoModulo });
                if (Modulo != null)
                {
                    c.NoModulo = Modulo.NoModulo;
                    c.NoArea = Modulo.NoArea;
                    c.CoArea = Modulo.CoModulo;
                }

                MenuModel Menu = await OneAsync<MenuModel>("Seguridad/MenuApi/GetById", new MenuModel() { CoModulo = c.CoModulo, CoMenu = c.CoMenu });
                if (Menu != null)
                {
                    c.NoMenu = Menu.NoMenu;
                }
            }

            ViewBag.ModuloCol = await Seguridad_Modulo_GetAllActivo(_cache);
            return PartialView(c);

        }

    }
}