using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Mozo.Model.Maestro;
using Mozo.Model;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class PersonaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public PersonaController(
             IHttpClientFactory _httpClientFactory,
             IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }
        public async Task<IActionResult> Index(PersonaModel c)
        {
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            return View(c);
        }
        //public async Task<IActionResult> IndexUsuario(PersonaModel c)
        //{
        //    ViewBag.EmpresaModuloCol = await Seguridad_EmpresaModulo_GetAllActivo(new EmpresaModuloModel() { CoEmpresa = Yo.CoEmpresa });
        //    return View(c);
        //}
        public IActionResult IndexModal(PersonaModel c)
        {
            //c.IdContainer
            return View(c);
        }


        public async Task<IActionResult> GetById(PersonaModel c)
        {
           
            c = await OneAsync<PersonaModel>("Maestro/PersonaApi/GetById", c);
            //int? CoTipoPersona = c.CoTipoPersona;
            //c.CoTipoPersona = CoTipoPersona;
          

            ViewBag.EstadoCivilCol = await Maestro_TipoGeneral_GetAllActivo(_cache,new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.EstadoCivil },c.CoEstadoCivil.Text());
            ViewBag.DepartamentoCol = await Maestro_Ubigeo_GetAllDepartamento(_cache, c.CoDepartamento.Text());
            ViewBag.ProvinciaCol = await Maestro_Ubigeo_GetAllProvincia(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento }, c.CoProvincia.Text());
            ViewBag.DistritoCol = await Maestro_Ubigeo_GetAllDistrito(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento, CoProvincia = c.CoProvincia },  c.CoDistrito.Text());
            ViewBag.RubroCol = await Maestro_Tipo_GetAllActivo(_cache, new TipoModel() { CoEmpresa = c.CoEmpresa, CoModulo = EnuSeguridad.Modulo.MaestroAdministrador.CoModulo, CoGrupo = EnuTipo.Maestro.Rubro.CoGrupo }, c.CoRubro.Text());
            ViewBag.AreaCol = await Maestro_Tipo_GetAllActivo(_cache, new TipoModel() { CoEmpresa = c.CoEmpresa, CoModulo = EnuSeguridad.Modulo.MaestroAdministrador.CoModulo, CoGrupo = EnuTipo.Maestro.Area.CoGrupo }, c.CoArea.Text());
            ViewBag.CargoCol = await Maestro_Tipo_GetAllActivo(_cache, new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Maestro.Cargo.CoGrupo }, c.CoCargo.Text());
            ViewBag.ProfesionCol = await Maestro_Tipo_GetAllActivo(_cache, new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Maestro.Profesion.CoGrupo }, c.CoProfesion.Text());
            ViewBag.TipoDocumentoCol = await Maestro_TipoGeneral_GetAllActivo(_cache, new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.TipoDocumento }, c.CoTipoDocumento.Text(), 1);
            c.CoTabPermiso = EnuSeguridad.CoTabPermiso.Persona;

            Tuple<PersonaModel, CtlUpload> Modelo = new Tuple<PersonaModel, CtlUpload>(
                c,
                await FileUpload(new CtlUpload()
                {
                    TxEndProcessFunction = "persona.loadImage",
                    TipoArchivo = EnuTipoGeneral.FormatoArchivo.Maestro.FotoPersona,
                    TxImageName = "ImgPersona",
                    Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona })
                })

             );          

           
            return PartialView(Modelo);

        }

        public async Task<IActionResult> GetAll(PersonaModel c)
        {
            c.PageSize = 12;
            IEnumerable<PersonaModel> PersonaCol  = await ListAsync<IEnumerable<PersonaModel>>("Maestro/PersonaApi/GetAll", c);
            PersonaCol = PersonaCol.Paging(c.PageIndex, c.PageSize);
            foreach (PersonaModel ItemPersona in PersonaCol)
            {
                IEnumerable<TipoPersonaModel> TipoPersonaCol = await ListAsync<IEnumerable<TipoPersonaModel>>("Maestro/TipoPersonaApi/GetAllByEmpresaActive", new TipoPersonaModel() { CoEmpresa = ItemPersona.CoEmpresa, CoPersona = ItemPersona.CoPersona });
                ItemPersona.TipoPersonaCol = TipoPersonaCol.ToList();
                //IEnumerable<TelCorModel> TelCorCol = await Async<IEnumerable<TelCorModel>>("Maestro/TelCorApi/GetAll", new TelCorModel() { CoEmpresa = ItemPersona.CoEmpresa, CoPersona = ItemPersona.CoPersona });
                //ItemPersona.TelCorCol = TelCorCol.ToList();
            }
           
            return PartialView(PersonaCol);
        }


        public async Task<IActionResult> GetAllModal(PersonaModel c)
        {            
            IEnumerable<PersonaModel> r = await ListAsync<IEnumerable<PersonaModel>>("Maestro/PersonaApi/GetAllModal", c);
            return PartialView(r.Paging(c.PageIndex, c.PageSize));
        }


    }
}

