using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers.api
{
    [ApiController]
    [Route("Boga/[controller]")]
    [Produces("application/json")]
    public class DocumentoApiController : BaseApiController
    {
        private readonly IDocumentoService _documentoService;
        private readonly ILogger<DocumentoApiController> _logger;
        public DocumentoApiController(
            IHttpClientFactory _httpClientFactory
            , IDocumentoService documentoService, ILogger<DocumentoApiController> logger) : base(_httpClientFactory)
        {
            _documentoService = documentoService;
            _logger = logger;
        }
       

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] DocumentoModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoDocumento = _documentoService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _documentoService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }

                if (c.Archivo != null)
                {
                    c.Archivo.SetArchivoBlob();
                    _documentoService.UpdateArchivo(c);
                }

                return new JsonResult(new
                {
                    data = new DocumentoModel() { CoEmpresa = c.CoEmpresa, CoDocumento = c.CoDocumento, CoEstadoPagina = c.CoEstadoPagina },
                    success = true,
                    message = EnuCommon.msgExito("Se grabo el registro")
                });
            }
            else
            {
                return new JsonResult(new
                {
                    data = c,
                    success = false,
                    Message = Mensajee()
                });
            }
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] DocumentoModel c)
        {
            _documentoService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] DocumentoModel c)
        {
            _documentoService.UpdateState(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }



        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] DocumentoModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _documentoService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }



        [HttpGet]
        [Route("[action]")]
        public IActionResult GetLastDocumento([FromQuery] DocumentoModel c)
        {
            c.NuDocumento = _documentoService.GetLastDocumento(c);

            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se obtuvo el número de documento")
            });
        }


    }
}
