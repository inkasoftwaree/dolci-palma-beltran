using Microsoft.AspNetCore.Mvc;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;


namespace Boga.ViewComponents
{
    public class GetAllRubroViewComponent : ViewComponent
    {
        private ITipoService _tipoService;
        public GetAllRubroViewComponent(ITipoService tipoService)
        {
            _tipoService = tipoService;
        }

        public IViewComponentResult Invoke(TipoModel c)
        {
            IEnumerable<TipoModel> AreaPracticaCol = _tipoService.GetAll(new TipoModel() { CoEmpresa = Yoo.CoEmpresa, CoGrupo = EnuTipo.Empresa.AreaPractica.CoGrupo });


            ViewBag.ActivePage = EnuBogaExt.ActivePage.Rubro.Index;
            //@await Html.PartialAsync("~/Views/Service/Components/Index.cshtml", Item)
            return View("~/Views/Components/GetAllRubro.cshtml", AreaPracticaCol);
            //  return View("Index", c);
        }




    }
}
