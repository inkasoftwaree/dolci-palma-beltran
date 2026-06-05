using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Api.Helper;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
      
    [Route("Seguridad/[controller]")]
   
    public class MenuApiController : BaseApiController
    {
       

        private readonly IMenuService _menuService;
        private readonly IPaginaService _paginaService;
        public MenuApiController(
          IMenuService menuService    
            ,IPaginaService paginaService
     )
        {
            _paginaService = paginaService;
            _menuService = menuService;
        }

     

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] MenuModel c)
        {
            c.CoMenu = _menuService.Insert(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] MenuModel c)
        {
            _menuService.Update(c);
            return Ok(c);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] MenuModel c)
        {
            _menuService.Delete(c);
            return Ok(c);
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] MenuModel c)
        {
            _menuService.UpdateState(c);
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] MenuModel c)
        {
            c = _menuService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public ActionResult<IEnumerable<MenuModel>> GetAllMenu([FromQuery] MenuModel c)
        {
            IEnumerable<MenuModel> r = MenuSeguridad.GetAllMenu(c, _menuService, _paginaService);
            return Ok(r);

            //  IEnumerable<MenuModel> r = HelperMenu.GetAllMenu(c, _serviceMenu, _servicePagina, 0);

        }

    }
}
