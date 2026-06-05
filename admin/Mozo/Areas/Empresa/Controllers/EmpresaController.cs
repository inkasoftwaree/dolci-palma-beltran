using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class EmpresaController : BaseController
    {
        private readonly ILogger<EmpresaController> _logger;
        public EmpresaController(
             IHttpClientFactory _httpClientFactory
             ,ILogger<EmpresaController> logger) : base(_httpClientFactory)
        {
            _logger = logger;
        }
       
        public IActionResult TabEmpresa(EmpresaModel c)
        {
            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            c.CoTabEmpresa = EnuEmpresa.CoTabEmpresa.Perfil;
            return View(c);
        }

        public async Task<IActionResult> GetById(EmpresaModel c)
        {
            c = await OneAsync<EmpresaModel>("Empresa/EmpresaApi/GetById", c);           
            return PartialView(c);
        }

        public async Task<IActionResult> GetById2()
        {
            EmpresaModel c  = await OneAsync<EmpresaModel>("Empresa/EmpresaApi/GetById", new EmpresaModel() { CoEmpresa = Yo.CoEmpresa });
            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(EmpresaModel c)
        {
            IEnumerable<EmpresaModel> r = await ListAsync<IEnumerable<EmpresaModel>>("Maestro/EmpresaApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
