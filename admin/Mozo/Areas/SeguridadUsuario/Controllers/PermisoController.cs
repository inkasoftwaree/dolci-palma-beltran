using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Helper;
using System.Net.Http;

namespace Mozo.Areas.SeguridadUsuario.Controllers
{
    [Area("SeguridadUsuario")]
    public class PermisoController : BaseController
    {
        public PermisoController(
             IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
           
        }

        public IActionResult Index(PermisoModel c)
        {
            return View("~/Areas/seguridad/Views/Permiso/IndexUsuario.cshtml", c);
        }



    }
}