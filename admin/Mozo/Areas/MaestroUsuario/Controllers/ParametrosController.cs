using Microsoft.AspNetCore.Mvc;
using Mozo.Helper;
using Mozo.Model.Maestro;
using System.Net.Http;

namespace Mozo.Areas.MaestroUsuario.Controllers
{
    [Area("MaestroUsuario")]
    public class ParametrosController : BaseController
    {
        public ParametrosController(
           IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
          
        }
        public IActionResult Index(ParametroModel c)
        {
            return View("~/Areas/maestro/Views/Parametros/Index.cshtml", c);
        }


    }
}