using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;

namespace Boga.Controllers
{
    public class AlsoController : Controller
    {
        private readonly ILogger<AlsoController> _logger;

        private ITipoService _tipoService;
        public AlsoController(ILogger<AlsoController> logger)
        {
            _logger = logger;            
        }

        public IActionResult Index()
        {            
            ViewBag.ActivePage = EnuBogaExt.ActivePage.Also.Index;
            return View();
        }


    }
}
