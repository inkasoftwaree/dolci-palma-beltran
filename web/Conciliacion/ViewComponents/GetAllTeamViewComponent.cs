using Microsoft.AspNetCore.Mvc;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using System.Linq;


namespace Boga.ViewComponents
{
    public class GetAllTeamViewComponent : ViewComponent
    {
        private IPersonaService _personaService;

        private ITelCorService _telcorService;
        public GetAllTeamViewComponent(IPersonaService personaService, ITelCorService telcorService)
        {
            _personaService = personaService;
            _telcorService = telcorService;
        }

        public IViewComponentResult Invoke(TipoModel c)
        {
            List<PersonaModel> PersonaCol = _personaService.GetAll(new PersonaModel() { CoEmpresa = Yoo.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Abogado.CoTipoPersona }).ToList();
            foreach (PersonaModel ItemPersona in PersonaCol)
            {
                ItemPersona.TelCorCol = _telcorService.GetAll(new TelCorModel() { CoEmpresa = Yoo.CoEmpresa, CoPersona = ItemPersona.CoPersona, CoClasificacion = 2 }).ToList();

            }

            ViewBag.ActivePage = EnuBogaExt.ActivePage.Service.Index;
            //@await Html.PartialAsync("~/Views/Service/Components/Index.cshtml", Item)
            return View("~/Views/Components/GetAllTeam.cshtml", PersonaCol);
            //  return View("Index", c);
        }




    }
}
