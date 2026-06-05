using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class MenuController : BaseController
    {       
        public MenuController(
                IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
        }
        public IActionResult Index(MenuModel c)
        {
            return View(c);
        }


        public async Task<IActionResult> GetById(MenuModel c)
        {
            c = await OneAsync<MenuModel>("Seguridad/MenuApi/GetById", c);

            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                ModuloModel Modulo = await OneAsync<ModuloModel>("Seguridad/ModuloApi/GetById", new ModuloModel() { CoModulo = c.CoModulo });
                if (Modulo != null)
                {
                    c.NoModulo = Modulo.NoModulo;
                }
            }
           
            return PartialView(c);

        }

    }
}