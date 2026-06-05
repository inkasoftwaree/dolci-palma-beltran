using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Mozo.Helper;
using System.Net.Http;
using Mozo.Model.Soporte;
using System.Threading.Tasks;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Enu;
using System;
using Mozo.Model.Maestro;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Areas.Soporte.Controllers
{
    [Area("Soporte")]
    public class SoporteController : BaseController
    {
        private readonly IMemoryCache _cache;
        public SoporteController(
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
            ViewBag.SubCategoriaCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache,new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoGrupo = EnuTipo.Soporte.Categoria.CoGrupo });// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);
            ViewBag.EspecialistaCol = await Seguridad_ModuloUsuario_GetAllModulo(_cache, new Model.Seguridad.ModuloUsuarioModel() { CoEmpresa = Yo.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo }, Yo.CoPersona.Text() );// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);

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
           
            //Seguridad_ModuloUsuario_GetAllModulo
            return PartialView(r.Paging(c.PageIndex));


        }

        public async Task<IActionResult> GetById(SoporteModel c)
        {
            c = await OneAsync<SoporteModel>("Soporte/SoporteApi/GetById", c);

            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {               
                string HoyFecha = DateTime.Now.ToString("yyyy-MM-dd");
                string HoyHora = DateTime.Now.ToString("HH:mm");
                c.CoUsuarioRegistro = Yo.CoPersona;
                c.FeIngreso = HoyFecha;
                c.HoIngreso = HoyHora;
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {                
                string[] FeIngreso = c.FeIngreso.InputFecha();
                string[] FeCierre = c.FeCierre.InputFecha();
                string[] FeLimite = c.FeLimite.InputFecha();
                string[] FeCorreoEnviado = c.FeCorreoEnviado.InputFecha();

                c.FeIngreso = FeIngreso[0];
                c.HoIngreso = FeIngreso[1];
                c.FeCierre = FeCierre[0];
                c.HoCierre = FeCierre[1];
                c.FeLimite = FeLimite[0];
                c.HoLimite = FeLimite[1];
                c.FeCorreoEnviado = FeCorreoEnviado[0];
                c.HoCorreoEnviado = FeCorreoEnviado[1];              
            }

            Tuple<SoporteModel, CtlUpload> Modelo = new Tuple<SoporteModel, CtlUpload>(
            c,
            await FileUpload(new CtlUpload()
            {
                TxEndProcessFunction = "soporte.loadFile",
                TipoArchivo = EnuTipoGeneral.FormatoArchivo.Soporte.Sustento,
                //Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoSoporte = c.CoSoporte }),
                TxTitle = "Archivo"
            })

         );

            ViewBag.ClasificacionCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache, new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoGrupo = EnuTipo.Soporte.Categoria.CoGrupo }, c.CoSubClasificacion.Text());// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);
            ViewBag.EspecialistaCol = await Seguridad_ModuloUsuario_GetAllModulo(_cache, new Model.Seguridad.ModuloUsuarioModel() { CoEmpresa = Yo.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo }, c.CoEspecialista.Text());// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);


            return PartialView(Modelo);
        }

          

    }


        



    }
