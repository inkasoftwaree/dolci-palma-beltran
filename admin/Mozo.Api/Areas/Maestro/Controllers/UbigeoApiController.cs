using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Model;
using System.Collections.Generic;
using System.Linq;
namespace Mozo.Api.Areas.Maestro.Controllers
{
    [Route("Maestro/[controller]")]
    public class UbigeoApiController : BaseApiController
    {
        public IUbigeoService _ubigeoService;

        public UbigeoApiController(IUbigeoService c)
        {
            _ubigeoService = c;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllDepartamento([FromQuery] UbigeoModel c)
        {
            IEnumerable<UbigeoModel> r = _ubigeoService.GetAllDepartamento(c);
            ////r.Sort(new Sorter<UbigeoModel>("NoDepartamento ASC"));
            return Ok(r);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllProvincia([FromQuery] UbigeoModel c)//(int CO_GRUPO)
        {

            IEnumerable<UbigeoModel> r = _ubigeoService.GetAllProvincia(c);
            //r.Sort(new Sorter<UbigeoModel>("NoProvincia ASC"));
            return Ok(r);

        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllDistrito([FromQuery] UbigeoModel c)//(int CO_GRUPO)
        {
            IEnumerable<UbigeoModel> r = _ubigeoService.GetAllDistrito(c);
            //r.Sort(new Sorter<UbigeoModel>("NoDistrito ASC"));
            //r.Sort(new Sorter<BE_Ubigeo>("TXDISTRITO ASC"));
            return Ok(r);
        }





    }
}
