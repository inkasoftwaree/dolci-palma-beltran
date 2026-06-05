using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Empresa;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class ServicioEmpresaController : BaseController
    {      
        private readonly ILogger<ServicioEmpresaController> _logger;
        private readonly IMemoryCache _cache;
        public ServicioEmpresaController(
             IHttpClientFactory _httpClientFactory
            , ILogger<ServicioEmpresaController> logger
            , IMemoryCache cache) : base(_httpClientFactory)
        {           
            _logger = logger;
            _cache = cache;
        }

        public IActionResult Index(ServicioEmpresaModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(ServicioEmpresaModel c)
        {
            c = await OneAsync<ServicioEmpresaModel>("Empresa/ServicioApi/GetById", c);

            ViewBag.ServicioCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache, new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoGrupo = EnuTipo.Empresa.Servicio.CoGrupo });

            Tuple<ServicioEmpresaModel, CtlUpload> Modelo = new Tuple<ServicioEmpresaModel, CtlUpload>(
                c,
                await FileUpload(new CtlUpload()
                {
                    TxEndProcessFunction = "servicioempresa.loadImage",
                    TipoArchivo = EnuTipoGeneral.FormatoArchivo.Empresa.ServicioImagen,
                    TxImageName = "ImgServicioClienteOne",
                    Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoServicio = c.CoServicio })
                })
            );


            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(ServicioEmpresaModel c)
        {
            IEnumerable<ServicioEmpresaModel> r = await ListAsync<IEnumerable<ServicioEmpresaModel>>("Empresa/ServicioApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
