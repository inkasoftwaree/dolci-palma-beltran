using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.AppMaestro.Interface.Service;
using Mozo.AppSeguridad.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mozo.Model.Maestro;
using Mozo.Model;

namespace Mozo.Api.Areas.Maestro.Controllers
{
    
    [Route("Maestro/[controller]")]
    public class PersonaApiController : BaseApiController
    {
        private readonly IPersonaService _personaService;
        private readonly IPersonaExternalService _personaExternalService;
        private readonly ITipoPersonaService _tipoPersonaService;

        private readonly IPermisoExternalService _permisoExternalService;

        public ITelCorService _telCorService;
        public PersonaApiController(
              IPersonaService personaService
            , ITipoPersonaService tipoPersonaService
            , IPersonaExternalService personaExternalService
            , IPermisoExternalService permisoExternalService
            , ITelCorService telCorService
        )
        {
            _personaService = personaService;
            _tipoPersonaService = tipoPersonaService;
            _personaExternalService = personaExternalService;

            _permisoExternalService = permisoExternalService;
            _telCorService = telCorService;
        }

        //[HttpPost()]
        //[Route("[action]")]
        //public IActionResult InsertExternal([FromBody] PersonaModel Persona)
        //{
        //    if (Persona.NoPersona.EsNulo()) { msgAdvertencia("Ingrese nombre de la persona"); }
        //    if (Persona.NuDocumento.EsNulo()) { msgAdvertencia("Ingrese número de documento"); }
        //    if (Persona.CoEmpresa.Equals(0)) { msgAdvertencia("Seleccione empresa"); }

        //    PersonaModel PersonaTmp = _personaService.GetRepeat(Persona);
        //    if (PersonaTmp != null)
        //    {
        //        msgAdvertencia("Documento de Identidad repetido");
        //    }

        //    if (ModeloValido)
        //    {


        //        List<TipoPersonaModel> TipoPersonaCol = new List<TipoPersonaModel>();

        //        TipoPersonaCol.Add(new TipoPersonaModel()
        //        {
        //            CoEmpresa = Persona.CoEmpresa,
        //            CoTipoPersona = EnuTipoGeneral.TipoPersona.Boga.Parte.CoTipoPersona,
        //            CoEstReg = 1,
        //        });

        //        TipoPersonaCol.Add(new TipoPersonaModel()
        //        {
        //            CoEmpresa = Persona.CoEmpresa,
        //            CoTipoPersona = EnuTipoGeneral.TipoPersona.Seguridad.Sistema.CoTipoPersona,
        //            CoEstReg = 1,
        //        });

        //        // Datos que vienen de afuera
        //        List<TelCorModel> TelCorCol = new List<TelCorModel>();

        //        TelCorCol.Add(new TelCorModel()
        //        {
        //            CoEmpresa = Persona.CoEmpresa,
        //            CoClasificacion = 2,
        //            CoTipoTelCor = 1,
        //            NoTelCor = Persona.NoCorreo
        //        });
        //        TelCorCol.Add(new TelCorModel()
        //        {
        //            CoEmpresa = Persona.CoEmpresa,
        //            CoClasificacion = 1,
        //            CoTipoTelCor = 1,
        //            NoTelCor = Persona.NoTelefono
        //        });
        //        //Fin  Datos que vienen de afuera

        //        Persona.CoPersona = _personaExternalService.Insert(Persona, TelCorCol, TipoPersonaCol);

        //        if (Persona.CoPersona > 0)
        //        {

        //            PermisoModel Permiso = new PermisoModel()
        //            {
        //                CoPersona = Persona.CoPersona,
        //                NoUsuario = Persona.NuDocumento,
        //                NoClave = Persona.NoPersona.Substring(0, 2).Mayuscula() + Persona.NuDocumento,
        //                FeCaduca = DateTime.Now.AddDays(15).ToString("yyyyMMdd")
        //            };

        //            ModuloUsuarioModel ModuloUsuario = new ModuloUsuarioModel()
        //            {
        //                CoModulo = EnuSeguridad.Modulo.Boga.CoModulo,
        //                CoPersona = Persona.CoPersona,
        //                CoPerfil = EnuSeguridad.Modulo.Boga.Perfil.Cliente,
        //                FeExpiracion = Permiso.FeCaduca
        //            };

        //            Permiso.CoPermiso = _permisoExternalService.Insert(Permiso, ModuloUsuario);

        //            string Subject = $@"{Yo.NoEmpresa} - Envio de cuenta de acceso.";
        //            string Body = $@"Estimado señor {Persona.NoNombreCompleto}, ¡Muchas gracias por registrarse! Su usuario es: {Permiso.NoUsuario} y su clave es : {Permiso.NoClave} ¡Muchas gracias! {Yo.NoEmpresa}";
        //            Email.Send(Persona.NoCorreo, Subject, Body, Yo.NoCorreo, Yo.NoCorreoClave);

        //        }

        //        return new JsonResult(new
        //        {
        //            data = new PersonaModel() { CoEmpresa = Persona.CoEmpresa, CoTipoPersona = Persona.CoTipoPersona, CoPersona = Persona.CoPersona },
        //            success = true,
        //            message = EnuCommon.msgExito("Se grabo el registro")
        //        });

        //    }
        //    else
        //    {
        //        return new JsonResult(new
        //        {
        //            success = false,
        //            Message = Mensajee()
        //        });
        //    }

        //}

        [HttpPost()]
        [Route("[action]")]
        public IActionResult Insert([FromBody] PersonaModel c)
        {          
            if (c.NoPersona == null) { return BadRequest2("Ingrese nombre de la persona"); }
            if (c.CoEmpresa == null) { return BadRequest2("Seleccione empresa"); }
            PersonaModel Persona = _personaService.GetRepeat(c);
            if (Persona != null)
            {
                return BadRequest2("Documento de Identidad repetido");
            }
            c.CoUbigeo = string.Concat(c.CoDepartamento, c.CoProvincia, c.CoDistrito);
            c.CoPersona = _personaService.Insert(c);

            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _personaService.UpdateArchivo(c);
            }

            if (c.CoTipoPersona > 0)
            {
                _tipoPersonaService.InsertAndUpdate(new TipoPersonaModel()
                {
                    CoEmpresa = c.CoEmpresa,
                    CoModulo= c.CoModulo,
                    CoPersona = c.CoPersona,
                    CoTipoPersona = c.CoTipoPersona,
                    CoEstReg = 1,
                    CoUsuarioLogin = c.CoUsuarioLogin
                });
            }

            return Ok(c.GetBasicAttr());
        }


        [HttpPost()]
        [Route("[action]")]
        public IActionResult Update([FromBody] PersonaModel c)
        {

            if (c.NoPersona.EsNulo()) { return BadRequest2("Ingrese nombre de la persona"); }
            if (c.CoEmpresa.Equals(0)) { return BadRequest2("Seleccione empresa"); }
            PersonaModel Persona = _personaService.GetRepeat(c);
            if (Persona != null)
            {
                return BadRequest2("Documento de Identidad repetido");
            }
            c.CoUbigeo = string.Concat(c.CoDepartamento, c.CoProvincia, c.CoDistrito);
             _personaService.Update(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _personaService.UpdateArchivo(c);
            }

            if (c.CoTipoPersona > 0)
            {
                _tipoPersonaService.InsertAndUpdate(new TipoPersonaModel()
                {
                    CoEmpresa = c.CoEmpresa,
                    CoModulo = c.CoModulo,
                    CoPersona = c.CoPersona,
                    CoTipoPersona = c.CoTipoPersona,
                    CoEstReg = 1,
                    CoUsuarioLogin = c.CoUsuarioLogin
                });


             


            }
            return Ok(c.GetBasicAttr());  
        }


        //[HttpPost()]
        //[Route("[action]")]
        //public IActionResult UpdateArchivo([FromBody] PersonaModel c)
        //{
        //    c.Archivo.SetArchivoBlob();
        //    _personaService.UpdateArchivo(c);
        //    return Ok(c);
        //}


        [HttpPost()]
        [Route("[action]")]
        public IActionResult Delete([FromBody] PersonaModel c)
        {
            _personaService.Delete(c);
            return Ok(c);
        }


        [HttpPost()]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] PersonaModel c)
        {
            _personaService.UpdateState(c);
            return Ok(c);
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] PersonaModel c)
        {
            IEnumerable<PersonaModel> r = _personaService.GetAllActivo(c);
            return Ok(r);
        }



        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] PersonaModel c)
        {
            ArchivoModel Archivo = _personaService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo) : null;
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] PersonaModel c)
        {
            c = _personaService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);   
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] PersonaModel c)
        {         
            IEnumerable<PersonaModel> r = _personaService.GetAll(c);
            //foreach (PersonaModel ItemPersona in PersonaCol)
            //{
            //    ItemPersona.TipoPersonaCol = _tipoPersonaService.GetAll(new TipoPersonaModel() { CoEmpresa = ItemPersona.CoEmpresa, CoPersona = ItemPersona.CoPersona }).ToList();
            //    ItemPersona.TelCorCol = _telCorService.GetAllXPersona(new TelCorModel() { CoEmpresa = ItemPersona.CoEmpresa, CoPersona = ItemPersona.CoPersona }).ToList();
            //}

            //Tuple<List<PersonaModel>, PersonaModel> tuple = new Tuple<List<PersonaModel>, PersonaModel>(PersonaCol, c);

            return Ok(r);           
        }


        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllModal([FromQuery] PersonaModel c)
        {
            IEnumerable<PersonaModel> r = _personaService.GetAllModal(c);
            return Ok(r);
        }

    }
}
