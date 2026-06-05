using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Empresa.Boga.Controllers.api
{
    [ApiController]
    [Route("Empresa/[controller]")]
    [Produces("application/json")]
    public class BlogApiController : BaseApiController
    {
        private readonly IBlogService _blogService;
        private readonly ILogger<BlogApiController> _logger;
        public BlogApiController(IHttpClientFactory _httpClientFactory
            , IBlogService blogService, ILogger<BlogApiController> logger) : base(_httpClientFactory)
        {
            _blogService = blogService;
            _logger = logger;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetAll([FromBody] BlogModel c)
        //{
        //    var resultList = _blogService.GetAll(c);
        //    return Ok(resultList);
        //}

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult GetById([FromBody] BlogModel c)
        //{
        //    var result = _blogService.GetById(c);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] BlogModel c)
        {
            if (ModeloValido)
            {
                if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                {
                    c.CoBlog = _blogService.Insert(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }
                else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
                {
                    _blogService.Update(c);
                    c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                }

                if (c.Archivo != null)
                {
                    c.Archivo.SetArchivoBlob();
                    _blogService.UpdateArchivo(c);
                }

                return new JsonResult(new
                {
                    data = new BlogModel() { CoEmpresa = c.CoEmpresa, CoBlog = c.CoBlog, CoEstadoPagina = c.CoEstadoPagina },
                    success = true,
                    message = EnuCommon.msgExito("Se grabo el registro")
                });
            }
            else
            {
                return new JsonResult(new
                {
                    data = c,
                    success = false,
                    Message = Mensajee()
                });
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] BlogModel c)
        {
            _blogService.UpdateState(c);
            return new JsonResult(new
            {
                data = c,
                success = true,
                message = EnuCommon.msgExito("Se grabo el registro")
            });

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
        public async Task<ActionResult> GetByIdArchivo([FromQuery] BlogModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _blogService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }


    }
}
