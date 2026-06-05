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
    public class NotificacionController : BaseController
    {        
        private readonly ILogger<NotificacionController> _logger;
        public NotificacionController(
             IHttpClientFactory _httpClientFactory           
                                       , ILogger<NotificacionController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }

        public IActionResult Index(NotificacionModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(NotificacionModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                c.FeNotificacion = DateTime.Now.ToString("yyyyMMdd");
                c.NuAnno = DateTime.Now.ToString("yyyyy").Num();
                c.NuNotificacion  = await Async<int>("Boga/NotificacionApi/GetLastNotificacion", c);
                DocumentoModel Documento = await Async<DocumentoModel>("Boga/DocumentoApi/GetById", new DocumentoModel() { CoEmpresa = c.CoEmpresa, CoDocumento = c.CoDocumento });               
                if (Documento != null)
                {
                    c.NuDocumento = Documento.NuDocumento;
                    c.NuAnnoDocumento = Documento.NuAnno;
                    c.NoTipoDocumento = Documento.NoTipoDocumento;
                }
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c = await Async<NotificacionModel>("Boga/NotificacionApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            ViewBag.NotificadoCol = await Maestro_Persona_GetAllActivo(new PersonaModel() { CoEmpresa = Yo.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Notificado.CoTipoPersona });


            Tuple<NotificacionModel, CtlUpload> Modelo = new Tuple<NotificacionModel, CtlUpload>(
              c,
              await FileUpload(new CtlUpload()
              {
                  TxEndProcessFunction = "notificacion.loadNotificacion",
                  TipoArchivo = EnuTipoGeneral.FormatoArchivo.Boga.NotifiacionDocumento,
                  TxImageName = "ImgNotificacionOne",
                  Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoNotificacion = c.CoNotificacion }),
                  FlPreview = 0
              })

           );
            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(NotificacionModel c)
        {
            List<DocumentoModel> DocumentoCol = await Async<List<DocumentoModel>>("Boga/DocumentoApi/GetAll", new DocumentoModel() { CoEmpresa = c.CoEmpresa, CoExpediente = c.CoExpediente });            
            List<NotificacionModel> NotificacionCol = await Async<List<NotificacionModel>>("Boga/NotificacionApi/GetAll", c);
            foreach (DocumentoModel Documento in DocumentoCol)
            {
                Documento.NotificacionCol = NotificacionCol.FindAll(x => x.CoDocumento == Documento.CoDocumento);

            }
            return PartialView(DocumentoCol);
        }

    }
}
