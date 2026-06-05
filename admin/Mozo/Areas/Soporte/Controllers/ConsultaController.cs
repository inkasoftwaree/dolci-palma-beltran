using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Mozo.Helper;
using System.Net.Http;
using Mozo.Model.Soporte;
using System.Threading.Tasks;
using System.Text;
using Mozo.Comun.Helper.Global;
using System;
using Mozo.Comun.Helper.Enu;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Model.Maestro;
using System.Linq;

namespace Mozo.Areas.Soporte.Controllers
{
    [Area("Soporte")]
    public class ConsultaController : BaseController
    {
        private readonly IMemoryCache _cache;
        public ConsultaController(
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

            c.FeIngresoIni = DateTime.Now.ToString("yyyy-MM-dd");
            c.FeIngresoFin = DateTime.Now.ToString("yyyy-MM-dd");

            //GetAllXGrupoSubTipoActivo
            ViewBag.SubCategoriaCol = await Maestro_Tipo_GetAllHijoActivoXGrupo(_cache, new TipoModel() { CoEmpresa = Yo.CoEmpresa, CoGrupo = EnuTipo.Soporte.Categoria.CoGrupo });// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);
            ViewBag.EspecialistaCol = await Seguridad_ModuloUsuario_GetAllModulo(_cache, new Model.Seguridad.ModuloUsuarioModel() { CoEmpresa = Yo.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo }, Yo.CoPersona.Text());// Maestro_Ubigeo_GetAllDepartamento(c.CoDepartamento);

            return View(c);
        }


        //public IActionResult Get(SoporteModel c)
        //{

        //        if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
        //        {
        //            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
        //            string HoyFecha = DateTime.Now.ToString("yyyy-MM-dd");
        //            string HoyHora = DateTime.Now.ToString("HH:mm:ss");
        //            c.CoUsuarioAsignado = Yoo.CoUsuario;
        //            c.FeIngreso = HoyFecha;
        //            c.HoIngreso = HoyHora;
        //        }
        //        else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
        //        {
        //            c = _estadisticaService.GET(c);


        //            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
        //        }
        //        return PartialView(c);

        //}

        public async Task<IActionResult> GetAllXls(SoporteModel c)
        {          
            StringBuilder s = new StringBuilder();

            IEnumerable<SoporteModel> r = await ListAsync<IEnumerable<SoporteModel>>("Soporte/ReporteApi/GetAllXls", c);// _estadisticaService.GetAllQtArea(c).ToList();


            //string excelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            ////var productos = _context.Productos.AsNoTracking().ToList();
            //using (var libro = new ExcelPackage())
            //{
            //    var worksheet = libro.Workbook.Worksheets.Add("Productos");
            //    worksheet.Cells["A1"].LoadFromCollection(r, PrintHeaders: true);
            //    //foreach (SoporteModel Item  in r)
            //    //{
            //    //    worksheet.Column(col).AutoFit();
            //    //}

            //    // Agregar formato de tabla
            //    var tabla = worksheet.Tables.Add(new ExcelAddressBase(fromRow: 1, fromCol: 1, toRow: r.Count() + 1, toColumn: 5), "Soporte");
            //    tabla.ShowHeader = true;
            //    tabla.TableStyle = TableStyles.Light6;
            //    tabla.ShowTotal = true;

            //    return File(libro.GetAsByteArray(), excelContentType, "Soporte.xlsx");
            //}


            s.Append(r.ToString());

            this.Response.Headers.Add("Content-Disposition", "Soportes.xls");
            this.Response.ContentType = "application/vnd.ms-excel";
            byte[] buffer = Encoding.UTF8.GetBytes(s.ToString());

            return new JsonResult(new
            {
                file = File(buffer, "Soportes.xls".TypeMime(), "Soportes.xls")
            });

            //return File(buffer, "Soportes.xls".GetMimeTypeFile(), "Soportes.xls");
            // return File(new FS.FileServer().Descargar(fullPath), clsFunciones.GetMimeTypeFile(fileName));

            //if (ModeloValido)
            //{
            //    return PartialView(r.Paginar<BeSoporte>(c.NUPAGINAACTUAL));
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Mensaje", new { area = System.DBNull.Value });
            //}

        }



        public async Task<IActionResult> GetAllEstadistica(SoporteModel c)
        {
            EstadisticaModel Estadistica = new EstadisticaModel();
            Estadistica.AreaCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtArea", c);// _estadisticaService.GetAllQtArea(c).ToList();
            Estadistica.ClasificacionCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtClasificacion", c);//_estadisticaService.GetAllQtClasificacion(c).ToList();
            Estadistica.DiaCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtDia", c);// _estadisticaService.GetAllQtDia(c).ToList();
            Estadistica.DuracionCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtDuracion", c);// _estadisticaService.GetAllQtDuracion(c).ToList();
            Estadistica.EstadoCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtEstado", c);// _estadisticaService.GetAllQtEstado(c).ToList();
            Estadistica.ProblemaCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtProblema", c);//_estadisticaService.GetAllQtProblema(c).ToList();
            Estadistica.TipoSoporteCol = await ListAsync<List<SoporteModel>>("Soporte/EstadisticaApi/GetAllQtTipoSoporte", c);// _estadisticaService.GetAllQtTipoSoporte(c).ToList();
            return PartialView(Estadistica);
        }

    }
}