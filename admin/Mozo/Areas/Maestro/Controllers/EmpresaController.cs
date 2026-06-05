using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Mozo.Model.Maestro;
using Mozo.Model;
using System;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class EmpresaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public EmpresaController(
             IHttpClientFactory _httpClientFactory
             , IMemoryCache cache
        ) : base(_httpClientFactory)
        {
            _cache = cache;
        }

        public IActionResult Index(EmpresaModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(EmpresaModel c)
        {
             c = await OneAsync<EmpresaModel>("Maestro/EmpresaApi/GetById", c);            
            ViewBag.DepartamentoCol = await Maestro_Ubigeo_GetAllDepartamento(_cache,c.CoDepartamento);
            ViewBag.ProvinciaCol = await Maestro_Ubigeo_GetAllProvincia(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento }, c.CoProvincia);
            ViewBag.DistritoCol = await Maestro_Ubigeo_GetAllDistrito(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento, CoProvincia = c.CoProvincia }, c.CoDistrito);
           c.CoTabEmpresa = EnuEmpresa.CoTabEmpresa.Perfil;

            Tuple<EmpresaModel, CtlUpload> Modelo = new Tuple<EmpresaModel, CtlUpload>(
                c,
                await FileUpload(new CtlUpload()
                {
                    TxEndProcessFunction = "empresa.loadLogo",
                    TipoArchivo = EnuTipoGeneral.FormatoArchivo.Maestro.LogoEmpresa,
                    TxImageName = "ImgEmpresaOne",
                    Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa })
                })

             );
            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(EmpresaModel c)
        {
            List<EmpresaModel> EmpresaCol = await ListAsync<List<EmpresaModel>>("Maestro/EmpresaApi/GetAll", c);
            foreach (EmpresaModel Empresa in EmpresaCol)
            {
                Empresa.EmpresaModuloCol = await ListAsync<List<EmpresaModuloModel>>("Seguridad/EmpresaModuloApi/GetAllActivo", new EmpresaModuloModel() { CoEmpresa = Empresa.CoEmpresa });
             }
            return PartialView(EmpresaCol.Paging(c.PageIndex));
        }



    }
}
