using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Mozo.Helper;
using System.Net.Http;
using Mozo.Model.Soporte;
using System.Threading.Tasks;
using Mozo.Comun.Helper.Global;
using System.Linq;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using Microsoft.Extensions.Caching.Memory;
using System;

namespace Mozo.Areas.Soporte.Controllers
{
    [Area("Soporte")]
    public class EliminaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public EliminaController(
            IHttpClientFactory _httpClientFactory
            , IMemoryCache cache
       ) : base(_httpClientFactory)
        {
            _cache = cache;
        }


        public async Task<IActionResult> Index(SoporteModel c)
        {
            //c.CoUsuarioLogin = Yo.CoPersona;
            ViewBag.Grupo = EnuSoporte.Grupo.Soporte;
            //c.CoGrupo = EnuSoporte.Grupo.Soporte.CoGrupo;
            //if (Yoo.Soporte == null) {
            //    msgPeligro("No tiene grupo de soporte");
            //}


            c.FeIngresoIni = DateTime.Now.ToString("yyyy-MM-dd");
            c.FeIngresoFin = DateTime.Now.ToString("yyyy-MM-dd");

            //GetAllXGrupoSubTipoActivo
            ViewBag.SubCategoriaCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache, new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoGrupo = EnuTipo.Soporte.Categoria.CoGrupo });// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);
            ViewBag.EspecialistaCol = await Seguridad_ModuloUsuario_GetAllModulo(_cache, new Model.Seguridad.ModuloUsuarioModel() { CoEmpresa = Yo.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo }, Yo.CoPersona.Text());// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);

            return View(c);
        }

        public async Task<IActionResult> GetAll(SoporteModel c)
        {
            IEnumerable<SoporteModel> r = await ListAsync<IEnumerable<SoporteModel>>("Soporte/SoporteApi/GetAll", c); //;

            SeguimientoModel Seguimiento = new SeguimientoModel();
            foreach (SoporteModel Sopor in r)
            {
                Seguimiento.CoEmpresa = Sopor.CoEmpresa;
                Seguimiento.CoSoporte = Sopor.CoSoporte;
                Sopor.SeguimientoCol = await ListAsync<List<SeguimientoModel>>("Soporte/SeguimientoApi/GetAll", Seguimiento);

            }
                       
            return PartialView(r.Paging(c.PageIndex));

        }

    
    }
}