using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class ExpedienteBuscaController : BaseController
    {
       
        private readonly ILogger<ExpedienteController> _logger;
        public ExpedienteBuscaController(
                IHttpClientFactory _httpClientFactory
               ,ILogger<ExpedienteController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }

        public IActionResult Index(ExpedienteModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(ExpedienteModel c)
        {
            IEnumerable<ExpedienteModel> r = await Async<IEnumerable<ExpedienteModel>>("Boga/ExpedienteApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

        public IActionResult Tab(ExpedienteModel c)
        {
            //c.CoTabExpediente = EnuBoga.TabExpediente.Expediente;
            return View(c);
        }

        public async Task<IActionResult> GetByResponsable(ExpedienteModel c)
        {
            c = await Async<ExpedienteModel>("Boga/ExpedienteApi/GetById", c);
            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            ViewBag.ResponsableCol = await Maestro_Persona_GetAllActivo(new PersonaModel() { CoEmpresa = c.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Abogado.CoTipoPersona });

            return View(c);
        }



    }
}
