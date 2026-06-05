using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Mozo.Api.Areas.Maestro.Controllers
{
    [Route("Maestro/[controller]")]
    public class TipoApiController : BaseApiController
    {
        private readonly ITipoService _tipoService;
        //private readonly ILogger<ParametrosController> _logger;
        //private readonly IEncryptionServerSecurity _encryption;
        public TipoApiController(ITipoService c)
        {
            _tipoService = c;
        }
        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] TipoModel c)
        {
            c.CoTipo = _tipoService.Insert(c);
            return Ok(c);  
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] TipoModel c)
        {
            _tipoService.Update(c);
            return Ok(c);      
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] TipoModel c)
        {
            _tipoService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] TipoModel c)
        {
            _tipoService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] TipoModel c)
        {
            IEnumerable<TipoModel> r = _tipoService.GetAllActivo(c);
            return Ok(r);
        }




        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllGrupo([FromQuery] TipoModel c)
        {            
            IEnumerable<TipoModel> r = _tipoService.GetAllGrupo(c);
            return Ok(r);
        }




        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllHijoActivo([FromQuery] TipoModel c)
        {
            IEnumerable<TipoModel> r = _tipoService.GetAllHijoActivo(c);
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllHijoActivoXGrupo([FromQuery] TipoModel c)
        {
            IEnumerable<TipoModel> r = _tipoService.GetAllHijoActivoXGrupo(c);
            return Ok(r);
        }

        // IEnumerable<TipoModel> GetAllHijoActivoXGrupo(TipoModel c);


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] TipoModel c)
        {
            c = _tipoService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllHijo([FromQuery] TipoModel c)
        {
            IEnumerable<TipoModel> r = _tipoService.GetAllHijo(c);
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] TipoModel c)
        {
            IEnumerable<TipoModel> r = _tipoService.GetAll(c);
            foreach (TipoModel i in r)
                i.CoGrupoPadre = c.CoGrupoPadre;
            //r = r.Paginar(c.NuPagina);
            return Ok(r);          

        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByIdGrupo([FromQuery] TipoModel c)
        {
            c = _tipoService.GetByIdGrupo(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }



    }
}
