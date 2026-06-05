using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class ModuloController : BaseController
    {       
        public ModuloController(
               IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
        }
        public IActionResult Index(ModuloModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(ModuloModel c)
        {
            IEnumerable<ModuloModel> r = await ListAsync<IEnumerable<ModuloModel>>("Seguridad/ModuloApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

        public async Task<IActionResult> GetById(ModuloModel c)
        {
            c = await OneAsync<ModuloModel>("Seguridad/ModuloApi/GetById", c);           
            return PartialView(c);

        }

    }
}