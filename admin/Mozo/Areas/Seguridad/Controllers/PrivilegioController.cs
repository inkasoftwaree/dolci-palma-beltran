using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class PrivilegioController : BaseController
    {

        public PrivilegioController(
             IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {
          
        }
        public async Task<IActionResult> Index(PerfilModel c)
        {
            c = await OneAsync<PerfilModel>("Seguridad/PerfilApi/GetById", c);
            return View(c);
        }



        public async Task<IActionResult> GetAll(PerfilModel c)
        {
            IEnumerable<MenuModel> MenuCol = await ListAsync<IEnumerable<MenuModel>>("Seguridad/PrivilegioApi/GetAll", new PerfilModel() { CoModulo = c.CoModulo, CoPerfil = c.CoPerfil, CoEstReg =1 });

            //List<MenuModel> MenuCol = HelperMenu.GetAllMenu(new MenuModel() { CoModulo = c.CoModulo }, _menuService, _paginaService, 1).ToList();

            //IEnumerable<PerfilPrivilegioModel> _PrivilegioPerfilCol = await Async<IEnumerable<PerfilPrivilegioModel>>("Seguridad/PrivilegioApi/GetAll", new PerfilPrivilegioModel() { CoModulo = c.CoModulo, CoPerfil = c.CoPerfil });
            //List<PerfilPrivilegioModel> PrivilegioPerfilCol = _PrivilegioPerfilCol.ToList();
            ////List<PerfilPrivilegioModel> PrivilegioPerfilCol = _perfilPrivilegioService.GetAll(new PerfilPrivilegioModel() { CoModulo = c.CoModulo, CoPerfil = c.CoPerfil }).ToList();

            //PerfilPrivilegioModel tmp = null;

            //foreach (MenuModel Menu in MenuCol.ToList().AsNotNull())
            //{
            //    foreach (PaginaModel Pagina in Menu.PaginalCol.AsNotNull())
            //    {
            //        tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Pagina.CoModulo && x.CoMenu == Pagina.CoMenu && x.CoPagina == Pagina.CoPagina);
            //        if (tmp != null) { Pagina.CoEstReg = 1; }
            //        else { Pagina.CoEstReg = 0; }

            //        foreach (PaginaFlotanteModel Flotante in Pagina.PaginaFlotanteCol.AsNotNull())
            //        {
            //            tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu && x.CoPagina == Flotante.CoPagina);
            //            if (tmp != null) { Flotante.CoEstReg = 1; }
            //            else { Flotante.CoEstReg = 0; }
            //        }
            //        foreach (ServicioWebModel WebService in Pagina.ServicioWebCol.AsNotNull())
            //        {
            //            tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu && x.CoPagina == WebService.CoPagina);
            //            if (tmp != null) { WebService.CoEstReg = 1; }
            //            else { WebService.CoEstReg = 0; }
            //        }


            //        foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol.AsNotNull())
            //        {
            //            tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == SubPagina.CoModulo && x.CoMenu == SubPagina.CoMenu && x.CoPagina == SubPagina.CoPagina);
            //            if (tmp != null) { SubPagina.CoEstReg = 1; }
            //            else { SubPagina.CoEstReg = 0; }



            //            foreach (PaginaFlotanteModel Flotante in SubPagina.PaginaFlotanteCol.AsNotNull())
            //            {
            //                tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == Flotante.CoModulo && x.CoMenu == Flotante.CoMenu && x.CoPagina == Flotante.CoPagina);
            //                if (tmp != null) { Flotante.CoEstReg = 1; }
            //                else { Flotante.CoEstReg = 0; }
            //            }
            //            foreach (ServicioWebModel WebService in SubPagina.ServicioWebCol.AsNotNull())
            //            {
            //                tmp = PrivilegioPerfilCol.FirstOrDefault(x => x.CoModulo == WebService.CoModulo && x.CoMenu == WebService.CoMenu && x.CoPagina == WebService.CoPagina);
            //                if (tmp != null) { WebService.CoEstReg = 1; }
            //                else { WebService.CoEstReg = 0; }
            //            }



            //        }



            //    }
            //}


            return PartialView(MenuCol);



        }

    }
}