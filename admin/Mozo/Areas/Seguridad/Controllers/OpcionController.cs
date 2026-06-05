using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using Mozo.Comun.Helper.Global;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class OpcionController : BaseController
    {
        private readonly IMemoryCache _cache;
        public OpcionController(
                IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        public async Task<IActionResult> Index(MenuModel c)
        {

            ViewBag.ModuloCol = await Seguridad_Modulo_GetAllActivoSinArea(_cache);
            return View(c);
        }




        public async Task<IActionResult> GetAll(MenuModel c)
        {
            IEnumerable<MenuModel> r = await ListAsync<IEnumerable<MenuModel>>("Seguridad/MenuApi/GetAllMenu" , c);
            return PartialView(r);

        }



    }
}