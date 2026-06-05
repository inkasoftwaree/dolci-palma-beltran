using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
    [Route("Seguridad/[controller]")]
    public class PaginaApiController : BaseApiController
    {

        public readonly IPaginaService _paginaService;
        public PaginaApiController(IPaginaService paginaService)
        {
            _paginaService = paginaService;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] PaginaModel c)
        {
            c.CoPagina = _paginaService.Insert(c); 
            return Ok(c);           
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] PaginaModel c)
        {
             _paginaService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] PaginaModel c)
        {
            _paginaService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] PaginaModel c)
        {
            _paginaService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] PaginaModel c)
        {
            c = _paginaService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

    }
}
