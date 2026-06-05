using Microsoft.AspNetCore.Mvc;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Global;
using System.Threading.Tasks;

namespace Boga.Controllers.api
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class BlogApiController : ControllerBase
    {
        public IBlogService _blogService;

        public BlogApiController(IBlogService blogService)
        {
            _blogService = blogService;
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
