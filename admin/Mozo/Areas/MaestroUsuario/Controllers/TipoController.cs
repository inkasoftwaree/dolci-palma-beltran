using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Maestro;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;
using Mozo.Model.Seguridad;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.MaestroUsuario.Controllers
{
    [Area("MaestroUsuario")]
    public class TipoController : BaseController
    {
        private readonly IMemoryCache _cache;
        public TipoController(
               IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        public async Task<IActionResult> Index(TipoModel c)
        {    //  @await Html.PartialAsync("~/Areas/Seguridad/Views/Permiso/_ItemPermiso.cshtml", Item)
            ViewBag.ModuloCol = await Seguridad_EmpresaModulo_GetAllActivo(_cache, new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            return View("~/Areas/maestro/Views/Tipo/IndexUsuario.cshtml", c);
        }

    }
}