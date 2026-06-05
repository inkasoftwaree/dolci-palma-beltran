using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Mozo.Model.Maestro;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class PermisoController : BaseController
    {
        private readonly IMemoryCache _cache;
        public PermisoController(
                 IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }

        public async Task<IActionResult> GetAll(PermisoModel c)
        {
            IEnumerable<PermisoModel> r= await ListAsync<IEnumerable<PermisoModel>>("Seguridad/PermisoApi/GetAll", c);
            foreach (PermisoModel item in r.ToList())
            {
                ModuloUsuarioModel ModuloUsuario = new ModuloUsuarioModel();
                ModuloUsuario.CoEmpresa = item.CoEmpresa;
                ModuloUsuario.CoPersona = item.CoPersona;

                IEnumerable<ModuloUsuarioModel> ModuloUsuarioCol = await ListAsync<IEnumerable<ModuloUsuarioModel>>("Seguridad/ModuloUsuarioApi/GetAllPersona", c);
                item.ModuloUsuarioCol = ModuloUsuarioCol.ToList();

            }
            return PartialView(r.Paging(c.PageIndex));

        }



        public async Task<IActionResult> GetById(PermisoModel c)
        {

            c = await OneAsync<PermisoModel>("Seguridad/PermisoApi/GetById", c);
           
            //PersonaModel Persona = await Async<PersonaModel>("Maestro/PersonaApi/GetById", new PersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona });
            //if (Persona != null)
            //{
            //    c.NoPersona = Persona.NoPersona;
            //    c.NoApellidoP = Persona.NoApellidoP;
            //    c.NoApellidoM = Persona.NoApellidoM;
            //}


            c.CoTabPermiso = EnuSeguridad.CoTabPermiso.Permiso;
            return PartialView(c);
        }


        public async Task<IActionResult> Index(PermisoModel c)
        {
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            return View(c);
        }

        //public IActionResult IndexUsuario(PermisoModel c)
        //{
        //    return View(c);
        //}

    }
}