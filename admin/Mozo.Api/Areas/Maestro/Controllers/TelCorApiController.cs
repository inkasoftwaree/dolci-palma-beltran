using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Maestro.Controllers
{

    [Route("Maestro/[controller]")]
    public class TelCorApiController : BaseApiController
    {
        private readonly ITelCorService _telcorService;
        //private readonly ITipoService _tipoService;
        public TelCorApiController(ITelCorService telcorService)
        {
            _telcorService = telcorService;
            //  _tipoService = tipoService;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] TelCorModel c)
        {
            c.CoTelCor = _telcorService.Insert(c);
            return Ok(c);        
        }
        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] TelCorModel c)
        {
            _telcorService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] TelCorModel c)
        {

            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Eliminado;
            _telcorService.Delete(c);
            return Ok(c);

        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] TelCorModel c)
        {
            IEnumerable<TelCorModel> r = _telcorService.GetAll(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] TelCorModel c)
        {
            c = _telcorService.GetById(c); 
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

    }


}
