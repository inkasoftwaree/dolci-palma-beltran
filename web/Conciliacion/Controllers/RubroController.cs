using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;

namespace Boga.Controllers
{
    public class RubroController : Controller
    {
        private readonly ILogger<RubroController> _logger;

        private ITipoService _tipoService;
        public RubroController(ILogger<RubroController> logger, ITipoService tipoService)
        {
            _logger = logger;
            _tipoService = tipoService;
        }

        public IActionResult Index()
        {
            //IEnumerable<TipoModel> AreaPracticaCol = _tipoService.GetAll(new TipoModel() { CoEmpresa = Yoo.CoEmpresa, CoGrupo = Enu.Tipo.Empresa.AreaPractica });


            ViewBag.ActivePage = EnuBogaExt.ActivePage.Rubro.Index;
            return View();
        }


    }
}
