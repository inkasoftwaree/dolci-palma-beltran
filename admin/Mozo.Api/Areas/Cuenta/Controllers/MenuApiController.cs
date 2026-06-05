using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Api.Helper;
using Mozo.AppLogin.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Cuenta.Controllers
{
      
    [Route("Cuenta/[controller]")]
   
    public class MenuApiController : BaseApiController
    {
        public IPermisoService _permisoService;
        public IModuloUsuarioService _moduloUsuarioService;

        public IMenuService _menuService;
        public IPaginaService _paginaService;

        
        public MenuApiController(          
         IPermisoService permisoService
       , IModuloUsuarioService moduloUsuarioService
       , IMenuService menuService
       , IPaginaService paginaService
     )
        {
            _permisoService = permisoService;
            _moduloUsuarioService = moduloUsuarioService;

            _menuService = menuService;
            _paginaService = paginaService;

        }
    


        [HttpGet]
        [Route("[action]")]
        public ActionResult<IEnumerable<ModuloUsuarioModel>> GetAllModulo([FromQuery] ModuloUsuarioModel c)
        {
            return MenuLogin.GetAllModulo(c, _moduloUsuarioService, _menuService, _paginaService);
         
        }

    }
}
