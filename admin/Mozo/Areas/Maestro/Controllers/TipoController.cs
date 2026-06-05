using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Mozo.Model.Maestro;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class TipoController : BaseController
    {
        private readonly IMemoryCache _cache;
        public TipoController(
             IHttpClientFactory _httpClientFactory,
              IMemoryCache cache) : base(_httpClientFactory)
          
        { _cache = cache; }
        public async Task<IActionResult> Index(TipoModel c)
        {
           
                //TipoModel TipoTmp = await OneAsync<TipoModel>("Maestro/TipoApi/GetById", new TipoModel() { CoGrupo = 0, CoTipo = c.CoGrupo }); 
                //if (TipoTmp != null)
                //{
                //    c.NoGrupo = TipoTmp.NoTipo;
                //    c.NoModulo = TipoTmp.NoModulo;
                //    c.NoModuloDescripcion = TipoTmp.NoModuloDescripcion;
                //}
           
            ViewBag.ModuloCol = await Seguridad_EmpresaModulo_GetAllActivo(_cache, new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            
            return View(c);
        }
        //HelperMaestro
        public async Task<IActionResult> IndexHijo(TipoModel c)
        {
            
            TipoModel Tipo = await OneAsync<TipoModel>("Maestro/TipoApi/GetById", new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = c.CoGrupoPadre, CoTipo = c.CoTipoPadre });
            if (Tipo != null)
            {
                c.NoTipo = Tipo.NoTipo;
            }
            string viewHtml = this.RenderViewAsync("IndexHijo", c);
            return Json(new { entidad = c, vista = viewHtml, success = true });
        }

        public async Task<IActionResult> GetAll(TipoModel c)
        {  
            TipoModel Grupo = await OneAsync<TipoModel>("Maestro/TipoApi/GetByIdGrupo", new TipoModel() { CoGrupo = 0, CoTipo = c.CoGrupo });
            string viewHtml = null;
            if (Grupo != null)
            {
                IEnumerable<TipoModel> r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAll" , c);

                
                //IEnumerable<IGrouping<int?, TipoModel >> ddd = r.GroupBy(x => x.CoTipo);

                //foreach(IGrouping<int?, TipoModel> Item in ddd)
                //        {

                //    string sss = "";

                //}


                    foreach (TipoModel i in r)
                    i.CoGrupoPadre = Grupo.CoGrupoPadre;

                                
                viewHtml = this.RenderViewAsync("GetAll", r.Paging(c.PageIndex));
            }
            return Json(new { entidad = c, vista = viewHtml, success = true });
            //if (ModeloValido)
            //{

            //    //return PartialView();
            //}
            //else
            //{
            //    return Json(new { entidad = Grupo, vista = viewHtml, success = false });
            //    //return RedirectToAction("Index", "Mensaje", new { area = System.DBNull.Value });
            //}

        }


        public async Task<IActionResult> GetAllHijo(TipoModel c)
        {
            IEnumerable<TipoModel> r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAllHijo", c);
            return PartialView(r.Paging(c.PageIndex));

        }

        public async Task<IActionResult> GetById(TipoModel c)
        {
            c = await OneAsync<TipoModel>("Maestro/TipoApi/GetById", c);            
            return PartialView(c);
        }


        public async Task<IActionResult> GetByIdHijo(TipoModel c)
        {
            return await GetById(c);
        }


    }
}