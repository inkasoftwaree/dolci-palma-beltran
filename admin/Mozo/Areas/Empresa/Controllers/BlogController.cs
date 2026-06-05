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
    public class BlogController : BaseController
    {      
        private readonly ILogger<BlogController> _logger;
        private readonly IMemoryCache _cache;
        public BlogController(
            IHttpClientFactory _httpClientFactory
            , ILogger<BlogController> logger,
            IMemoryCache cache) : base(_httpClientFactory)
        {
            _logger = logger;
            _cache = cache;
        }

        public IActionResult Index(BlogModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(BlogModel c)
        {
            c = await OneAsync<BlogModel>("Empresa/BlogApi/GetById", c);
          
            ViewBag.AutorCol = await Maestro_Persona_GetAllActivo(_cache,new PersonaModel() { CoEmpresa = Yo.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Empresa.Bloguero.CoTipoPersona });
            ViewBag.AreaEstudioCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache, new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoGrupo = EnuTipo.Empresa.Servicio.CoGrupo });

            Tuple<BlogModel, CtlUpload> Modelo = new Tuple<BlogModel, CtlUpload>(
             c,
             await FileUpload(new CtlUpload()
             {
                 TxEndProcessFunction = "blog.loadImage",
                 TipoArchivo = EnuTipoGeneral.FormatoArchivo.Empresa.BlogImagen,
                 TxImageName = "ImgBlogOne",
                 Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoBlog = c.CoBlog })
             })
          );

            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(BlogModel c)
        {
            IEnumerable<BlogModel> r = await ListAsync<IEnumerable<BlogModel>>("Empresa/BlogApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
