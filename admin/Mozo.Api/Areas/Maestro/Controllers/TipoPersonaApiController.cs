using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppMaestro.Interface.Service;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using Mozo.Model.Maestro;

namespace Mozo.Api.Areas.Maestro.Controllers
{
    [Route("Maestro/[controller]")]
    public class TipoPersonaApiController : BaseApiController
    {
        private readonly ITipoPersonaService _tipoPersonaService;
        public readonly ITipoGeneralService _tipoGeneralService;
        public readonly IEmpresaModuloService _empresaModuloService;
        private readonly ILogger<TipoPersonaApiController> _logger;

        public TipoPersonaApiController(
                                        IEmpresaModuloService empresaModuloService
                                        ,ITipoGeneralService tipoGeneralService
                                        ,ITipoPersonaService tipoPersonaService
                                        ,ILogger<TipoPersonaApiController> logger
            )
        {
            _empresaModuloService = empresaModuloService;
            _tipoGeneralService = tipoGeneralService;
            _tipoPersonaService = tipoPersonaService;
            _logger = logger;
        }
      

        [HttpPost]
        [Route("[action]")]
        public IActionResult InsertAndUpdate([FromBody] TipoPersonaModel c)
        {
            c.CoTipoPersona = _tipoPersonaService.InsertAndUpdate(c);
            return Ok(c);
        }

        //[HttpGet]
        //[Route("[action]")]
        //public IActionResult GetAll([FromQuery] TipoPersonaModel c)
        //{
        //    List<TipoPersonaModel> TipoPersonaCol = new List<TipoPersonaModel>();
        //    IEnumerable<EmpresaModuloModel> EmpresaModuloCol = _empresaModuloService.GetAll(new EmpresaModuloModel() { CoEmpresa = c.CoEmpresa });
        //    foreach (EmpresaModuloModel ItemEmpresaModulo in EmpresaModuloCol)
        //    {
        //        IEnumerable<TipoGeneralModel> TipoGeneralCol = _tipoGeneralService.GetAllActivoByModulo(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.TipoPersonaa, CoModulo = ItemEmpresaModulo.CoModulo });
        //        foreach (TipoGeneralModel ItemTipoGeneral in TipoGeneralCol)
        //        {
        //            TipoPersonaCol.Add(
        //                    new TipoPersonaModel()
        //                    {
        //                        CoEmpresa = ItemEmpresaModulo.CoEmpresa,
        //                        CoPersona = c.CoPersona,
        //                        CoModulo = ItemEmpresaModulo.CoModulo,
        //                        NoModulo = ItemEmpresaModulo.NoModulo,
        //                        NoModuloDescripcion = ItemEmpresaModulo.NoModuloDescripcion,
        //                        CoTipoPersona = ItemTipoGeneral.CoTipo,
        //                        NoTipoPersona = ItemTipoGeneral.NoTipo,
        //                        CoEstReg = 0
        //                    }
        //                );
        //        }

        //    }

        //    IEnumerable<TipoPersonaModel> TipoPersonaInsertAndUpdateCol = _tipoPersonaService.GetAll(c);
        //    foreach (TipoPersonaModel ItemTipoGeneral in TipoPersonaInsertAndUpdateCol)
        //    {
        //        TipoPersonaModel TipoPersona = TipoPersonaCol.Find(x => x.CoModulo == ItemTipoGeneral.CoModulo && x.CoTipoPersona == ItemTipoGeneral.CoTipoPersona);
        //        if (TipoPersona != null)
        //        {
        //            TipoPersona.CoEstReg = 1;
        //        }

        //    }

        //    //Begin:: En caso de que se ingrese mediante la ventana flotante o modal
        //    if (c.CoTipoPersona > 0)
        //    {
        //        TipoPersonaCol.RemoveAll(x => x.CoTipoPersona != c.CoTipoPersona);
        //        foreach (TipoPersonaModel TipoPersona in TipoPersonaCol)
        //        {
        //            TipoPersona.FlDesabilitado = 1;
        //        }
        //    }
        //    //End:: En caso de que se ingrese mediante la ventana flotante o modal
        //    return Ok(TipoPersonaCol);

        //}


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllByEmpresa([FromQuery] TipoPersonaModel c)
        {
            IEnumerable<TipoPersonaModel> r = _tipoPersonaService.GetAllByEmpresa(c);
            return Ok(r);

        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllByEmpresaActive([FromQuery] TipoPersonaModel c)
        {
            IEnumerable<TipoPersonaModel> r = _tipoPersonaService.GetAllByEmpresaActive(c);
            return Ok(r);

        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllByModuloActive([FromQuery] TipoPersonaModel c)
        {
            IEnumerable<TipoPersonaModel> r = _tipoPersonaService.GetAllByModuloActive(c);
            return Ok(r);

        }

    }

}
