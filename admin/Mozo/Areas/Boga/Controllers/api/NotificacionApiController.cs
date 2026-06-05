using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.BlBoga.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers.api
{
    [ApiController]
    [Route("Boga/[controller]")]
    [Produces("application/json")]
    public class NotificacionApiController : BaseApiController
    {
        private readonly INotificacionService _notificacionService;
        private readonly ILogger<NotificacionApiController> _logger;
        public NotificacionApiController(IHttpClientFactory _httpClientFactory
            , INotificacionService notificacionService, ILogger<NotificacionApiController> logger) : base(_httpClientFactory)
        {
            _notificacionService = notificacionService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] NotificacionModel c)
        //{
        //    var resultList = _notificacionService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] NotificacionModel c)
        //{
        //    var result = _notificacionService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] NotificacionModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoNotificacion = _notificacionService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _notificacionService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }

                if (c.Archivo != null)
                {
                    c.Archivo.SetArchivoBlob();
                    _notificacionService.UpdateArchivo(c);
                }

                return new JsonResult(new
                {
                    data = new NotificacionModel() { CoEmpresa = c.CoEmpresa, CoDocumento = c.CoDocumento, CoNotificacion = c.CoNotificacion, CoEstadoPagina = c.CoEstadoPagina },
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
        public IActionResult Delete([FromBody] NotificacionModel c)
        {
            _notificacionService.Delete(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }


        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] NotificacionModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _notificacionService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }

    }
}
