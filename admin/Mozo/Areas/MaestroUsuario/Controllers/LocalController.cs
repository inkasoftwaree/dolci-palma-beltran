using Microsoft.AspNetCore.Mvc;
using Mozo.Helper;
using Mozo.Model.Maestro;
using System.Net.Http;

namespace Mozo.Areas.MaestroUsuario.Controllers
{
    [Area("MaestroUsuario")]
    public class LocalController : BaseController
    {
        public LocalController(
              IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
            
        }
        public IActionResult Index(LocalModel c)
        {
            return View("~/Areas/maestro/Views/Local/Index.cshtml", c);
        }


    }
}