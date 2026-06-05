using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Mozo.AppMaestro.Interface.Service;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Api.Areas.Maestro.Controllers
{
    
    [Route("Maestro/[controller]")]
    public class EmpresaApiController : BaseApiController
    {

        private readonly IEmpresaService _empresaService;
        private readonly ILogger<EmpresaApiController> _logger;
        public EmpresaApiController(IEmpresaService empresaService, ILogger<EmpresaApiController> logger)
        {
            _empresaService = empresaService;
            _logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Insert([FromBody] EmpresaModel c)
        {
            c.CoUbigeo = string.Concat(c.CoDepartamento, c.CoProvincia, c.CoDistrito);
            c.CoEmpresa = _empresaService.Insert(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _empresaService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());
        }


        [HttpPost]
        [Route("[action]")]
        public IActionResult Update([FromBody] EmpresaModel c)
        {
            c.CoUbigeo = string.Concat(c.CoDepartamento,c.CoProvincia,c.CoDistrito);
            _empresaService.Update(c);
            if (c.Archivo != null)
            {
                c.Archivo.SetArchivoBlob();
                _empresaService.UpdateArchivo(c);
            }
            return Ok(c.GetBasicAttr());
        }

        //[HttpPost]
        //[Route("[action]")]
        //private void UpdateArchivo(EmpresaModel c)
        //{
        //    c.Archivo.SetArchivoBlob();
        //    _empresaService.UpdateArchivo(c);
        //    //return Ok(c);
        //}

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delete([FromBody] EmpresaModel c)
        {
            var result = _empresaService.Delete(c);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateState([FromBody] EmpresaModel c)
        {
            var result = _empresaService.UpdateState(c);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("[action]")]
        public string GetByIdArchivo([FromQuery] EmpresaModel c)
        {
            ArchivoModel Archivo = _empresaService.GetByIdArchivo(c);
            return Archivo != null ? "data:" + Archivo.NoExtension.TypeMime() + ";base64," + Convert.ToBase64String(Archivo.BlArchivo): null;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetById([FromQuery] EmpresaModel c)
        {
            c = _empresaService.GetById(c);
            if (c == null)
                return NotFound2();
            return Ok(c);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAll([FromQuery] EmpresaModel c)
        {
            IEnumerable<EmpresaModel> r = _empresaService.GetAll(c);
            //return PartialView(EmpresaCol.Paginar(c.NuPagina));
            return Ok(r);
            //foreach (EmpresaModel Empresa in EmpresaCol)
            //{
            //    List<EmpresaModuloModel> TmpEmpresaModuloCol = _empresaModuloService.GetAll(new EmpresaModuloModel()
            //    {
            //        CoEmpresa = Empresa.CoEmpresa
            //    }).ToList();

            //    Empresa.EmpresaModuloCol = new List<EmpresaModulo2>();

            //    foreach (EmpresaModuloModel EmpresaModulo in TmpEmpresaModuloCol)
            //    {
            //        Empresa.EmpresaModuloCol.Add(
            //            new EmpresaModulo2()
            //            {
            //                NoModuloDescripcion = EmpresaModulo.NoModuloDescripcion,
            //                NoModulo = EmpresaModulo.NoModulo
            //            }
            //            );
            //    }

            //}
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetAllActivo([FromQuery] EmpresaModel c)
        {
            IEnumerable<EmpresaModel> r = _empresaService.GetAllActivo(c);          
            return Ok(r);
        }

    }
}
