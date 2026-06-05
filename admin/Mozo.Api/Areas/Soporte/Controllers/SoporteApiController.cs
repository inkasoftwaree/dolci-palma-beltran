using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppMaestro.Interface.Service;
using Mozo.AppSoporte.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Soporte;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

namespace Mozo.Areas.Soporte.Controllers {

  
    [Route("Soporte/[controller]")]    
    public class SoporteApiController : BaseApiController
    {
        private readonly ISoporteService _soporteService;
        private readonly ITipoService _tipoService;
        private readonly IPersonaService _personaService;
        private readonly ILogger<SoporteApiController> _logger;

        public SoporteApiController(
            ISoporteService soporteService
            , ITipoService tipoService
            , IPersonaService personaService,
            ILogger<SoporteApiController> logger)
        {
            _soporteService = soporteService;
            _personaService = personaService;
            _tipoService = tipoService;
            _logger = logger;
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] SoporteModel c)
        {
            TipoModel Tipo = _tipoService.GetById(new TipoModel() {CoEmpresa = c.CoEmpresa, CoTipo = c.CoSubClasificacion, CoGrupo = EnuTipo.Soporte.SubCategoria.CoGrupo});
            if (Tipo != null){
                c.CoClasificacion = Tipo.CoTipoPadre;
            }

            PersonaModel Persona = _personaService.GetById(new PersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoCliente });
            if (Persona != null)
            {
                c.CoArea = Persona.CoArea;
            }
            //Array arr = c.CoClasificacionCoSubClasificacion.Split("X");
            //c.CoClasificacion = int.Parse(arr.GetValue(0).ToString());
            //c.CoSubClasificacion = int.Parse(arr.GetValue(1).ToString());

            c.CoSoporte = _soporteService.Insert(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _soporteService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());

        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] SoporteModel c)
        {
            TipoModel Tipo = _tipoService.GetById(new TipoModel() { CoEmpresa = c.CoEmpresa, CoTipo = c.CoSubClasificacion, CoGrupo = EnuTipo.Soporte.SubCategoria.CoGrupo });
            if (Tipo != null)
            {
                c.CoClasificacion = Tipo.CoTipoPadre;
            }
            //Array arr = c.CoClasificacionCoSubClasificacion.Split("X");
            //c.CoClasificacion = int.Parse(arr.GetValue(0).ToString());
            //c.CoSubClasificacion = int.Parse(arr.GetValue(1).ToString());
            _soporteService.Update(c);

            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _soporteService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] SoporteModel c)
        {
            _soporteService.Delete(c);
            return Ok(c);
            
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] SoporteModel c)
        {
            IEnumerable<SoporteModel> r = _soporteService.GetAll(c);
            return Ok(r);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] SoporteModel c)
        {
            c = _soporteService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }


       
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByIdArchivo([FromQuery] SoporteModel c)
        {
            ArchivoModel Archivo = _soporteService.GetByIdArchivo(c);
            if (c == null)
                return NotFound2();

            return new JsonResult(new
            {
                file = File(Archivo.BlArchivo, Archivo.NoExtension.TypeMime(), Archivo.NoArchivoConExtension)
            }); 
        }






    }
}
