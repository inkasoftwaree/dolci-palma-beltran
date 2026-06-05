using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Boga;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mozo.Api.Areas.Boga.Controllers
{    
    [Route("Boga/[controller]")]   
    public class DocumentoApiController : BaseApiController
    {
        private readonly IDocumentoService _documentoService;
        private readonly ILogger<DocumentoApiController> _logger;
        public DocumentoApiController(IDocumentoService documentoService, ILogger<DocumentoApiController> logger)
        {
            _documentoService = documentoService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult<DocumentoModel> Insert([FromBody] DocumentoModel c)
        {
            c.CoDocumento = _documentoService.Insert(c);
            return CreatedAtAction("GetById", new { CoDocumento = c.CoDocumento, CoEmpresa = c.CoEmpresa }, c);
        }

        [HttpPost]
        [Route("[action]")]
        public DocumentoModel Update([FromBody] DocumentoModel c)
        {
            _documentoService.Update(c);
            return c;
        }

        [HttpPost]
        [Route("[action]")]
        public DocumentoModel UpdateArchivo([FromBody] DocumentoModel c)
        {
            c.Archivo.SetArchivoBlob();
            _documentoService.UpdateArchivo(c);
            return c;
        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<DocumentoModel> Delete([FromBody] DocumentoModel c)
        {
            _documentoService.Delete(c);
            return  c;
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult<DocumentoModel> UpdateState([FromBody] DocumentoModel c)
        {
            _documentoService.UpdateState(c);
            return c;
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult<DocumentoModel> GetById([FromQuery] DocumentoModel c)
        {
            c=  _documentoService.GetById(c);
            if (c == null)
                return NotFound2();
            return c;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<DocumentoModel> GetAll([FromQuery] DocumentoModel c)
        {
            IEnumerable<DocumentoModel> r = _documentoService.GetAll(c);
            r = r.OrderByDescending(x => x.FeDocumento);
            return r;
        }


        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] DocumentoModel c)
        {
            ArchivoModel Archivo = _documentoService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }


        [HttpGet]
        [Route("[action]")]
        public DocumentoModel GetLastDocumento([FromQuery] DocumentoModel c)
        {
            c.NuDocumento = _documentoService.GetLastDocumento(c);
            return c;           
        }


    }
}
