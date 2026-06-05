using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using System.Collections.Generic;
namespace Mozo.Api.Areas.Maestro.Controllers
{
    [Route("Maestro/[controller]")]
    public class TipoGeneralApiController : BaseApiController
    {
        private readonly ITipoGeneralService _tipoGeneralService;
        //private readonly ILogger<ParametrosController> _logger;
        //private readonly IEncryptionServerSecurity _encryption;
        public TipoGeneralApiController(ITipoGeneralService c)
        {
            _tipoGeneralService = c;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] TipoGeneralModel c)
        {
            c = _tipoGeneralService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByIdModulo([FromQuery] TipoGeneralModel c)
        {
            c = _tipoGeneralService.GetByIdModulo(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] TipoGeneralModel c)
        {
            //c.CoGrupo = EnuTipoGeneral.TipoPersonaa;
            IEnumerable<TipoGeneralModel> TipoGeneralCol = _tipoGeneralService.GetAllActivo(c);
            return Ok(TipoGeneralCol);
        }



        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivoByModulo([FromQuery] TipoGeneralModel c)
        {
            //GetAllTipoPersonaActivo
            IEnumerable<TipoGeneralModel> TipoGeneralCol = _tipoGeneralService.GetAllActivoByModulo(c);
            return Ok(TipoGeneralCol);
        }

        //[HttpGet]
        //[Route("[action]")]
        //public IActionResult GetAllModuloActivo([FromQuery] TipoGeneralModel c)
        //{
        //    IEnumerable<TipoGeneralModel> TipoGeneralCol = _tipoGeneralService.GetAllModuloActivo(c);
        //    return Ok(TipoGeneralCol);
        //}


    }
}
