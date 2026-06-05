using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using Mozo.Model.Empresa;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class BandejaEntradaController : BaseController
    {
        private readonly ILogger<BandejaEntradaController> _logger;
        public BandejaEntradaController(
             IHttpClientFactory _httpClientFactory
            , ILogger<BandejaEntradaController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }
    
        public IActionResult Index(BandejaEntradaModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(BandejaEntradaModel c)
        {
            c = await OneAsync<BandejaEntradaModel>("Empresa/BandejaEntradaApi/GetById", c);

            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c.CoEstReg = 0;
                await PostAsync<BandejaEntradaModel>("Empresa/BandejaEntradaApi/UpdateState", c);               
            }
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(BandejaEntradaModel c)
        {
            IEnumerable<BandejaEntradaModel> r = await ListAsync<IEnumerable<BandejaEntradaModel>>("Empresa/BandejaEntradaApi/GetAll", c);
            //return PartialView(r.Paginar(c.NuPagina));
            return PartialView(r);
        }


        public async Task<IActionResult> GetAllEtiqueta()
        {

            // IEnumerable<TipoModel> TipoCol =   _tipoService.GetAllActivo(new TipoModel() { CoEmpresa = Yoo.CoEmpresa, CoGrupo = EnuTipo.Empresa.BandejaEtiqueta.CoGrupo });
            ViewBag.QtUnRead = await OneAsync<int>("Empresa/BandejaEntradaApi/GetQtUnRead", new BandejaEntradaModel() { CoEmpresa = Yo.CoEmpresa });
            //    return PartialView(TipoCol);
            return PartialView();
        }

    }
}
