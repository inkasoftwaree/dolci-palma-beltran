using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class ExpedienteClienteBuscaController : BaseController
    {       
        private readonly ILogger<ExpedienteController> _logger;
        public ExpedienteClienteBuscaController(
                IHttpClientFactory _httpClientFactory
              , ILogger<ExpedienteController> logger) : base(_httpClientFactory)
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


    }
}
