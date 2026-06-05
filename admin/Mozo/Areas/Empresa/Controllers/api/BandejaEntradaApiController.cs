using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;

namespace Mozo.Areas.Empresa.Controllers.api
{
    [ApiController]
    [Route("Empresa/[controller]")]
    [Produces("application/json")]
    public class BandejaentradaApiController : BaseApiController
    {
        private readonly IBandejaEntradaService _bandejaentradaService;
        private readonly ILogger<BandejaentradaApiController> _logger;
        public BandejaentradaApiController(IHttpClientFactory _httpClientFactory
            , IBandejaEntradaService bandejaentradaService, ILogger<BandejaentradaApiController> logger) : base(_httpClientFactory)
        {
            _bandejaentradaService = bandejaentradaService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] BandejaEntradaModel c)
        //{
        //    var resultList = _bandejaentradaService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] BandejaEntradaModel c)
        //{
        //    var result = _bandejaentradaService.GetById(c);
        //    return Ok(result);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult Insert([FromBody] BandejaEntradaModel c)
        //{
        //    var result = _bandejaentradaService.Insert(c);
        //    return Ok(result);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult Update([FromBody] BandejaEntradaModel c)
        //{
        //    var result = _bandejaentradaService.Update(c);
        //    return Ok(result);
        //}


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateFavorito([FromBody] BandejaEntradaModel c)
        {
            if (c.FlFavorito == 1)
            {
                c.FlFavorito = 0;
            }
            else
            {
                c.FlFavorito = 1;
            }
            var result = _bandejaentradaService.UpdateFavorito(c);
            return Ok(result);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] IEnumerable<BandejaEntradaModel> BandejaEntradCol)
        {
            foreach (BandejaEntradaModel Item in BandejaEntradCol)
            {
                Item.FlSitReg = "I";
                var result = _bandejaentradaService.Delete(Item);
            }


            return new JsonResult(new
            {
                //data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UnDelete([FromBody] IEnumerable<BandejaEntradaModel> BandejaEntradCol)
        {
            foreach (BandejaEntradaModel Item in BandejaEntradCol)
            {
                Item.FlSitReg = "A";
                var result = _bandejaentradaService.Delete(Item);
            }


            return new JsonResult(new
            {
                //data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });
        }





    }
}
