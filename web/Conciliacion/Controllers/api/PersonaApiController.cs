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
    public class PersonaApiController : ControllerBase
    {
        public IPersonaService _personaService;

        public PersonaApiController(IPersonaService personaService)
        {
            _personaService = personaService;
        }


        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetByIdArchivo([FromQuery] PersonaModel c)
        {
            return await Task.Run(() =>
            {
                ArchivoModel Archivo = _personaService.GetByIdArchivo(c);
                return Archivo != null ? File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime()) : null;

            });
        }


    }
}
