using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Seguridad.Controllers
{
    [Area("Seguridad")]
    public class ModuloUsuarioController : BaseController
    {
        private readonly IMemoryCache _cache;
        public ModuloUsuarioController(
                 IHttpClientFactory _httpClientFactory
             , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        public IActionResult Index(ModuloUsuarioModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetAll(ModuloUsuarioModel c)
        {
            IEnumerable<ModuloUsuarioModel> r = await ListAsync<IEnumerable<ModuloUsuarioModel>>("Seguridad/ModuloUsuarioApi/GetAllPersona", c);
            return PartialView(r);
        }

        public async Task<IActionResult> GetById(ModuloUsuarioModel c)
        {
            c = await OneAsync<ModuloUsuarioModel>("Seguridad/ModuloUsuarioApi/GetById", c);
           ViewBag.EmpresaModuloCol = await Seguridad_EmpresaModulo_GetAllActivo(_cache, new EmpresaModuloModel() { CoEmpresa = c.CoEmpresa });
            ViewBag.PerfilCol = await Seguridad_Perfil_GetAllActivo(_cache, new PerfilModel() { CoModulo = c.CoModulo });
            return PartialView(c);


        }


        public async Task<IActionResult> GetConfigModuloSoporte(ModuloUsuarioModel c)
        {
            c = await OneAsync<ModuloUsuarioModel>("Seguridad/ModuloUsuarioApi/GetById", c);
            if (c.TxConfiguracion.NoNulo())
            {
                c = c.TxConfiguracion.Deserializa<ModuloUsuarioModel>();
            }
            return PartialView(c);

        }



    }
}