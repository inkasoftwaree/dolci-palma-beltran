using Microsoft.AspNetCore.Mvc;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using System.Linq;


namespace Boga.ViewComponents
{
    public class GetAllServicioEmpresaViewComponent : ViewComponent
    {
        private IServicioEmpresaService _servicioEmpresaService;
        public GetAllServicioEmpresaViewComponent(IServicioEmpresaService servicioEmpresaService)
        {
            _servicioEmpresaService = servicioEmpresaService;
        }

        public IViewComponentResult Invoke(ServicioEmpresaModel c)
        {
            IEnumerable<ServicioEmpresaModel> ServicioEmpresaCol = _servicioEmpresaService.GetAll(new ServicioEmpresaModel() { CoEmpresa = Yoo.CoEmpresa });

            IEnumerable<ServicioEmpresaPadreModel> ServicioEmpresaPadreCol = ServicioEmpresaCol.GroupBy(x => new { x.CoServicioPadre, x.NoServicioPadre, x.NuOrden })
                         .Select(y => new ServicioEmpresaPadreModel()
                         {
                             NuOrden = y.Key.NuOrden,
                             CoServicioPadre = y.Key.CoServicioPadre,
                             NoServicioPadre = y.Key.NoServicioPadre,
                             ServicioEmpresaCol = y.ToList()
                         }
                         );

            //foreach (var i in newList)
            //{
            //    //s.Append("<li class='navigation-header open'>");
            //    //s.Append(string.Concat("<span>", i.NoArea, "</span><i data-toggle='tooltip' data-placement='right' data-original-title='", i.NoArea, "' class='ft-more-horizontal ft-minus'></i>"));
            //    //s.Append("</li>");

            //    _origenChildren = i.children;
            //    Carguito(i, url,true, PaginaSeleccionada);
            //}

            // Tuple<IEnumerable<ServicioModel>, IEnumerable<ServicioModel>> tuple = new Tuple<IEnumerable<ServicioModel>, IEnumerable<ServicioModel>>(ServicioPadreCol, ServicioCol);

            ViewBag.ActivePage = EnuBogaExt.ActivePage.Service.Index;
            //@await Html.PartialAsync("~/Views/Service/Components/Index.cshtml", Item)
            return View("~/Views/Components/GetAllServicioEmpresa.cshtml", ServicioEmpresaPadreCol);
            //  return View("Index", c);
        }




    }
}
