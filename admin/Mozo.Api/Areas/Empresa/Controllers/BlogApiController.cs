using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Empresa;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Api.Empresa.Boga.Controllers
{
    [Route("Empresa/[controller]")]
    public class BlogApiController : BaseApiController
    {
        private readonly IBlogService _blogService;
        private readonly ILogger<BlogApiController> _logger;
        public BlogApiController(IBlogService blogService, ILogger<BlogApiController> logger)
        {
            _blogService = blogService;
            _logger = logger;
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] BlogModel c)
        {
            c.CoBlog = _blogService.Insert(c);
            return Ok(c);
       
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] BlogModel c)
        {
            _blogService.Update(c);
            return Ok(c);   
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateArchivo([FromBody] BlogModel c)
        {
            c.Archivo.SetArchivoBlob();
            _blogService.UpdateArchivo(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] BlogModel c)
        {
            _blogService.UpdateState(c);
            return Ok(c);

        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] BlogModel c)
        {
            var result = _blogService.Delete(c);
            return Ok(result);
        }



        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] BlogModel c)
        {
            ArchivoModel Archivo = _blogService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] BlogModel c)
        {
            c = _blogService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] BlogModel c)
        {
            IEnumerable<BlogModel> r = _blogService.GetAll(c);
            //return PartialView(r.Paginar(c.NuPagina));
            return Ok(r);
        }

    }
}
