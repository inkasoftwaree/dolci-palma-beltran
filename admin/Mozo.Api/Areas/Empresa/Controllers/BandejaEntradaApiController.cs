using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Empresa.Controllers
{   
    [Route("Empresa/[controller]")]
    public class BandejaentradaApiController : BaseApiController
    {
        private readonly IBandejaEntradaService _bandejaentradaService;
        private readonly ILogger<BandejaentradaApiController> _logger;
        public BandejaentradaApiController(IBandejaEntradaService bandejaentradaService, ILogger<BandejaentradaApiController> logger)
        {
            _bandejaentradaService = bandejaentradaService;
            _logger = logger;
        }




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
            _bandejaentradaService.UpdateFavorito(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] IEnumerable<BandejaEntradaModel> BandejaEntradCol)
        {
            foreach (BandejaEntradaModel Item in BandejaEntradCol)
            {
                Item.FlSitReg = "I";
                int result = _bandejaentradaService.Delete(Item);
            }
            return Ok(new
            {               
                success = true,             
            });
          
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UnDelete([FromBody] IEnumerable<BandejaEntradaModel> BandejaEntradCol)
        {
            foreach (BandejaEntradaModel Item in BandejaEntradCol)
            {
                Item.FlSitReg = "A";
                int result = _bandejaentradaService.Delete(Item);
            }

            return Ok(new
            {
                success = true,
            });
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] BandejaEntradaModel c)
        {
            c = _bandejaentradaService.GetById(c);
            if (c == null)
                return NotFound2();

            c.CoEstReg = 0;
            _bandejaentradaService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] BandejaEntradaModel c)
        {
            IEnumerable<BandejaEntradaModel> r = _bandejaentradaService.GetAll(c);
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetQtUnRead([FromQuery] BandejaEntradaModel c)
        {
            int Qt =_bandejaentradaService.GetQtUnRead(c);
            return Ok(Qt);
        }


    }
}
