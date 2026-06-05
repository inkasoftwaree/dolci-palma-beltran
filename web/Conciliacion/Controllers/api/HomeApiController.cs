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
    public class HomeApiController : ControllerBase
    {
        public IEmpresaService _empresaService;

        public HomeApiController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }



        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] EmpresaModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _empresaService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }



    }
}
