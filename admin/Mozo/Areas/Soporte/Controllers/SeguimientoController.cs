using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Mozo.Helper;
using System.Net.Http;
using Mozo.Model.Soporte;
using System.Threading.Tasks;
using Mozo.Comun.Helper.Enu;
using System;
using Mozo.Comun.Helper.Global;

namespace Mozo.Areas.Soporte.Controllers
{
    [Area("Soporte")]
    public class SeguimientoController : BaseController
    {

        public SeguimientoController(
          IHttpClientFactory _httpClientFactory
     ) : base(_httpClientFactory)
        {
        }

        public async Task<IActionResult> GetAll(SeguimientoModel c)
        {
            IEnumerable<SeguimientoModel> r = await ListAsync<IEnumerable<SeguimientoModel>>("Soporte/SeguimientoApi/GetAll", c); // _seguimientoService.GetAll(c).ToList();
            return PartialView(r);
        }

        public async Task<IActionResult> GetById(SeguimientoModel c)
        {
            c = await OneAsync<SeguimientoModel>("Soporte/SeguimientoApi/GetById", c);
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                string HoyFecha = DateTime.Now.ToString("yyyy-MM-dd");
                string HoyHora = DateTime.Now.ToString("HH:mm");
                c.FeIngreso = HoyFecha;
                c.HoIngreso = HoyHora;
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                // _seguimientoService.GetById(c);
                string[] FeIngreso = c.FeIngreso.InputFecha();
                c.FeIngreso = FeIngreso[0];
                c.HoIngreso = FeIngreso[1];
            }

            Tuple<SeguimientoModel, CtlUpload> Modelo = new Tuple<SeguimientoModel, CtlUpload>(
                  c,
                  await FileUpload(new CtlUpload()
                  {
                      TxEndProcessFunction = "seguimiento.loadFile",
                      TipoArchivo = EnuTipoGeneral.FormatoArchivo.Soporte.Sustento,
                      Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoSoporte = c.CoSoporte, CoSeguimiento = c.CoSeguimiento }),
                      TxTitle = "Archivo"
                  })

               );



            return PartialView(Modelo);

        }




    }
}