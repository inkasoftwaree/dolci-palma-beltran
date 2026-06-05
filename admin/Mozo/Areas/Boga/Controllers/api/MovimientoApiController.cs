using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppBoga.Interface.Service;
using Mozo.BlBoga.Model;
using Mozo.Helper;
using System.Net.Http;

namespace Mozo.Areas.Boga.Controllers.api
{
    [ApiController]
    [Route("Boga/[controller]")]
    [Produces("application/json")]
    public class MovimientoApiController : BaseApiController
    {
        private readonly IMovimientoService _movimientoService;
        private readonly ILogger<MovimientoApiController> _logger;
        public MovimientoApiController(IHttpClientFactory _httpClientFactory
            , IMovimientoService movimientoService, ILogger<MovimientoApiController> logger) : base(_httpClientFactory)
        {
            _movimientoService = movimientoService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult GetAll([FromBody] MovimientoModel c)
        {
            var resultList = _movimientoService.GetAll(c);
            return Ok(resultList);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult GetById([FromBody] MovimientoModel c)
        {
            var result = _movimientoService.GetById(c);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] MovimientoModel c)
        {
            var result = _movimientoService.Insert(c);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] MovimientoModel c)
        {
            var result = _movimientoService.Update(c);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] MovimientoModel c)
        {
            var result = _movimientoService.Delete(c);
            return Ok(result);
        }

    }
}
