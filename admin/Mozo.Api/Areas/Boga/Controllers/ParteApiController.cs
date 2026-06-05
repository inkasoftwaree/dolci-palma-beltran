using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Boga;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Boga.Controllers
{
    [Route("Boga/[controller]")]
    public class ParteApiController : BaseApiController
    {
        private readonly IParteService _parteService;
        private readonly ILogger<ParteApiController> _logger;
        public ParteApiController(IParteService parteService, ILogger<ParteApiController> logger)
        {
            _parteService = parteService;
            _logger = logger;
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] ParteModel c)
        {
            c = _parteService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] ParteModel c)
        {
            IEnumerable<ParteModel> r = _parteService.GetAll(c);
            return Ok(r);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] ParteModel c)
        {
            c.CoParte = _parteService.Insert(c);
            return Ok(c);           
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] ParteModel c)
        {
            _parteService.Update(c);
            return Ok(c);          
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] ParteModel c)
        {
            _parteService.Delete(c);
            return Ok(c);
        }

    }
}
