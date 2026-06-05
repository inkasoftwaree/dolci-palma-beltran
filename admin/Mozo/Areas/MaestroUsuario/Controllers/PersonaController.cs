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
    public class PersonaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public PersonaController(
               IHttpClientFactory _httpClientFactory
            , IMemoryCache cache
             ) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        public async Task<IActionResult> Index(PersonaModel c)
        {
            ViewBag.EmpresaModuloCol = await Seguridad_EmpresaModulo_GetAllActivo(_cache,new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            return View("~/Areas/maestro/Views/Persona/IndexUsuario.cshtml", c);
        }




    }
}


