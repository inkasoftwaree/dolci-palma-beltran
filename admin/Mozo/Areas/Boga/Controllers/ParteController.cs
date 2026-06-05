using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using Mozo.Model.Boga;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class ParteController : BaseController
    {       
        private readonly ILogger<ParteController> _logger;
        public ParteController(
              IHttpClientFactory _httpClientFactory
           , ILogger<ParteController> logger) : base(_httpClientFactory)
        {          
            _logger = logger;
        }

        public IActionResult Index(ParteModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(ParteModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
               c = await Async<ParteModel>("Boga/ParteApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            ViewBag.TipoParteCol = await Maestro_Tipo_GetAllActivo(new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Boga.ParteExpediente.CoGrupo });
            ViewBag.PersonaCol = await Maestro_Persona_GetAllActivo(new PersonaModel() { CoEmpresa = c.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Parte.CoTipoPersona });
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(ParteModel c)
        {
            IEnumerable<ParteModel> r = await Async<IEnumerable<ParteModel>>("Boga/ParteApi/GetAll", c);
            return PartialView(r);
        }

    }
}
