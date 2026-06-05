using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class DocumentoController : BaseController
    {      
        private readonly ILogger<DocumentoController> _logger;
        public DocumentoController(
                 IHttpClientFactory _httpClientFactory            
               , ILogger<DocumentoController> logger) : base(_httpClientFactory)
        {
           
            _logger = logger;
        }

        public async Task<IActionResult> Index(ExpedienteModel c)
        {
            c = await Async<ExpedienteModel>("Boga/ExpedienteApi/GetById", c);
            return View(c);
        }

        public async Task<IActionResult> GetById(DocumentoModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                c.NuAnno = DateTime.Now.ToString("yyyy").Num();
                c.FeDocumento = DateTime.Now.ToString("yyyyMMdd");
                //c.NuDocumento = _documentoService.GetLastDocumento(c);
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c = await Async<DocumentoModel>("Boga/DocumentoApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }

            ViewBag.TipoDocumentoCol = await Maestro_Tipo_GetAllActivo(new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Boga.TipoDocumento.CoGrupo });

            Tuple<DocumentoModel, CtlUpload> Modelo = new Tuple<DocumentoModel, CtlUpload>(
               c,
               await FileUpload(new CtlUpload()
               {
                   TxEndProcessFunction = "documento.loadDocumento",
                   TipoArchivo = EnuTipoGeneral.FormatoArchivo.Boga.DocumentoExpediente,
                   TxImageName = "ImgEmpresaOne",
                   Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa }),
                   FlPreview = 0
               })

            );
            // jesenia zabolla, ALQUIOLER DE DEPA 
     
            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(DocumentoModel c)
        {
            IEnumerable<DocumentoModel> r = await Async<IEnumerable<DocumentoModel>>("Boga/DocumentoApi/GetAll", c);
            r = r.OrderByDescending(x => x.FeDocumento);
            return PartialView(r);
        }

    }
}
