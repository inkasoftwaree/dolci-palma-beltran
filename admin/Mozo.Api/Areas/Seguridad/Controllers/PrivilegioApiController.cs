using Microsoft.AspNetCore.Mvc;
using Mozo.Api.Helper;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Areas.Seguridad.Controllers
{
   
    [Route("Seguridad/[controller]")]
    public class PrivilegioApiController : BaseApiController
    {       
        public readonly IPerfilService _perfilService;
        public readonly IPerfilPrivilegioService _perfilPrivilegioService;
        public readonly IMenuService _menuService;
        public readonly IPaginaService _paginaService;

        public PrivilegioApiController(IPerfilService perfilService
            , IPerfilPrivilegioService perfilPrivilegioService
            , IMenuService menuService
             , IPaginaService paginaService
            )
        {
            _perfilService = perfilService;
            _perfilPrivilegioService = perfilPrivilegioService;
            _menuService = menuService;
            _paginaService = paginaService;
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] PerfilModel c)
        {
            _perfilPrivilegioService.Delete(new PerfilPrivilegioModel() { CoPerfil = c.CoPerfil, CoModulo = c.CoModulo });

            foreach (PerfilPrivilegioModel item in c.PerfilPrivilegioCol)
            {
                item.CoUsuarioLogin = c.CoUsuarioLogin;
                _perfilPrivilegioService.Insert(item);

            }
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] PerfilModel c)
        {
            List<MenuModel> MenuCol = MenuSeguridad.GetAllMenu(new MenuModel() { CoModulo = c.CoModulo, CoEstReg = 1 }, _menuService, _paginaService).ToList();

            List<PerfilPrivilegioModel> PrivilegioPerfilCol = _perfilPrivilegioService.GetAll(new PerfilPrivilegioModel() { CoModulo = c.CoModulo, CoPerfil = c.CoPerfil }).ToList();

            PerfilPrivilegioModel tmp = null;

            foreach (MenuModel Menu in MenuCol.AsNotNull())
            {
                foreach (PaginaModel Pagina in Menu.PaginalCol.AsNotNull())
                {
                    tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Pagina.CoModulo && x.CoMenu == Pagina.CoMenu && x.CoPagina == Pagina.CoPagina);
                    if (tmp != null) { Pagina.CoEstReg = 1; }
                    else { Pagina.CoEstReg = 0; }

                    foreach (PaginaFlotanteModel Flotante in Pagina.PaginaFlotanteCol.AsNotNull())
                    {
                        tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu && x.CoPagina == Flotante.CoPagina);
                        if (tmp != null) { Flotante.CoEstReg = 1; }
                        else { Flotante.CoEstReg = 0; }
                    }
                    foreach (ServicioWebModel WebService in Pagina.ServicioWebCol.AsNotNull())
                    {
                        tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu && x.CoPagina == WebService.CoPagina);
                        if (tmp != null) { WebService.CoEstReg = 1; }
                        else { WebService.CoEstReg = 0; }
                    }


                    foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol.AsNotNull())
                    {
                        tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == SubPagina.CoModulo && x.CoMenu == SubPagina.CoMenu && x.CoPagina == SubPagina.CoPagina);
                        if (tmp != null) { SubPagina.CoEstReg = 1; }
                        else { SubPagina.CoEstReg = 0; }



                        foreach (PaginaFlotanteModel Flotante in SubPagina.PaginaFlotanteCol.AsNotNull())
                        {
                            tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu && x.CoPagina == Flotante.CoPagina);
                            if (tmp != null) { Flotante.CoEstReg = 1; }
                            else { Flotante.CoEstReg = 0; }
                        }
                        foreach (ServicioWebModel WebService in SubPagina.ServicioWebCol.AsNotNull())
                        {
                            tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu && x.CoPagina == WebService.CoPagina);
                            if (tmp != null) { WebService.CoEstReg = 1; }
                            else { WebService.CoEstReg = 0; }
                        }



                    }



                }
            }


            return Ok(MenuCol);



        }




    }
}
