using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Boga;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Api.Areas.Boga.Controllers
{
    [Route("Boga/[controller]")]
    public class NotificacionApiController : BaseApiController
    {
        private readonly INotificacionService _notificacionService;
        private readonly ILogger<NotificacionApiController> _logger;
        public NotificacionApiController(INotificacionService notificacionService, ILogger<NotificacionApiController> logger)
        {
            _notificacionService = notificacionService;
            _logger = logger;
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetLastNotificacion([FromQuery] NotificacionModel c)
        {
            c.NuNotificacion = _notificacionService.GetLastNotificacion(c); 
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] NotificacionModel c)
        {
            c = _notificacionService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] NotificacionModel c)
        {
            c.CoNotificacion = _notificacionService.Insert(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] NotificacionModel c)
        {
            _notificacionService.Update(c);
            return Ok(c);     
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateArchivo([FromBody] NotificacionModel c)
        {
            c.Archivo.SetArchivoBlob();
            _notificacionService.UpdateArchivo(c);
            return Ok(c);  
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] NotificacionModel c)
        {
            _notificacionService.Delete(c);
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] NotificacionModel c)
        {
            ArchivoModel Archivo = _notificacionService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }

    }
}
