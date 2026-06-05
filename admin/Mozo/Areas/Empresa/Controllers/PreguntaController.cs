using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using Mozo.Model.Empresa;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class PreguntaController : BaseController
    {
        private readonly ILogger<PreguntaController> _logger;
        public PreguntaController(
             IHttpClientFactory _httpClientFactory
            , ILogger<PreguntaController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }

        public IActionResult Index(PreguntaModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(PreguntaModel c)
        {
            c = await OneAsync<PreguntaModel>("Empresa/PreguntaApi/GetById", c);           
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(PreguntaModel c)
        {
            IEnumerable<PreguntaModel> r = await ListAsync<IEnumerable<PreguntaModel>>("Empresa/PreguntaApi/GetAll", c);
            r = r.OrderBy(x => x.NuOrden);
            return PartialView(r);
        }

    }
}
