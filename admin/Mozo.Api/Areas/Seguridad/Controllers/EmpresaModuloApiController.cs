using Microsoft.AspNetCore.Mvc;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using System.Linq;
namespace Mozo.Api.Areas.Seguridad.Controllers
{
    [Route("Seguridad/[controller]")]
    public class EmpresaModuloApiController : BaseApiController
    {
        public IEmpresaModuloService _empresaModuloService;      
        public IModuloService _moduloService;
        public EmpresaModuloApiController( 
            IEmpresaModuloService empresaModuloService
           ,IModuloService moduloService
        )
        {
            _moduloService = moduloService;
            _empresaModuloService = empresaModuloService;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] EmpresaModuloModel c)
        {
            _empresaModuloService.Update(c);
            return Ok(c);
        }



        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] EmpresaModuloModel c)
        {           
            IEnumerable<EmpresaModuloModel> EmpresaModuloCol = _empresaModuloService.GetAllActivo(c);
            EmpresaModuloCol= EmpresaModuloCol.OrderBy(x => x.NuOrden);
            return Ok(EmpresaModuloCol);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] EmpresaModuloModel c)
        {
            List<ModuloModel> ModuloCol = _moduloService.GetAllActivo().ToList();
            List<EmpresaModuloModel> EmpresaModuloCol = _empresaModuloService.GetAll(c).ToList();
            foreach (ModuloModel Item in ModuloCol)
            {
                EmpresaModuloModel EmpresaModulo = EmpresaModuloCol.Find(x => x.CoModulo == Item.CoModulo);
                if (EmpresaModulo != null)
                {
                    Item.CoEstReg = 1;
                }
                else
                {
                    Item.CoEstReg = 0;
                }
            }
            foreach (ModuloModel Item in ModuloCol)
            {
                Item.CoEmpresa = c.CoEmpresa;
            }
            return Ok(ModuloCol);
           
        }


    }
}
