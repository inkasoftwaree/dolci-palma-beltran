using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class EmpresaModuloController : BaseController
    {      
        public EmpresaModuloController(
              IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {}

        public IActionResult Index(EmpresaModuloModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(EmpresaModuloModel c)
        {
            IEnumerable<ModuloModel> ModuloCol = await ListAsync<IEnumerable<ModuloModel>>("Seguridad/EmpresaModuloApi/GetAll", c);
            return PartialView(ModuloCol);
        }

    }
}