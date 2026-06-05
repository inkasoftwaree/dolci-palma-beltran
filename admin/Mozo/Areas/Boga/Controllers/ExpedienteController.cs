using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Boga;
using Mozo.Model.Maestro;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Boga.Controllers
{
    [Area("Boga")]
    public class ExpedienteController : BaseController
    {        
        private readonly ILogger<ExpedienteController> _logger;
        public ExpedienteController(
                 IHttpClientFactory _httpClientFactory
               , ILogger<ExpedienteController> logger) : base(_httpClientFactory)
        {           
            _logger = logger;
        }

        public async Task<IActionResult> GetById(ExpedienteModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                c.NuAnno = DateTime.Now.ToString("yyyy").Num();
                c.FeExpediente = DateTime.Now.ToString("yyyyMMdd");
                c.NuExpediente = await Async<int>("Boga/ExpedienteApi/GetLastExpediente", c);
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c = await Async<ExpedienteModel>("Boga/ExpedienteApi/GetById", c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            c.CoTabExpediente = EnuBoga.TabExpediente.Expediente;

            ViewBag.MateriaCol = await Maestro_Tipo_GetAllActivo(new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupo = EnuTipo.Boga.MateriaExpediente.CoGrupo });
            ViewBag.SubMateriaCol = await Maestro_Tipo_GetAllHijoActivo(new TipoModel() { CoEmpresa = c.CoEmpresa, CoGrupoPadre = EnuTipo.Boga.MateriaExpediente.CoGrupo, CoTipoPadre = c.CoMateria });

            ViewBag.ResponsableCol = await Maestro_Persona_GetAllActivo(new PersonaModel() { CoEmpresa = c.CoEmpresa, CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Abogado.CoTipoPersona });
            return PartialView(c);
        }

        public async Task<IActionResult> GetByIdHead(ExpedienteModel c)
        {
            c = await Async<ExpedienteModel>("Boga/ExpedienteApi/GetByIdHead", c);
            c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            return PartialView(c);
        }


    }
}
