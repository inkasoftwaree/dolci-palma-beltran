using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Boga.Controllers
{
    public class ServicioEmpresaController : Controller
    {
        private readonly ILogger<ServicioEmpresaController> _logger;
        private ITipoService _tipoService;
        private IServicioEmpresaService _servicioService;
        public ServicioEmpresaController(ILogger<ServicioEmpresaController> logger
                    , ITipoService tipoService
                    , IServicioEmpresaService servicioService)
        {
            _logger = logger;
            _tipoService = tipoService;
            _servicioService = servicioService;
        }

        public IActionResult Index()
        {
            //IEnumerable<TipoModel> CasoEstudioCol =   _tipoService.GetAll(new TipoModel() { CoEmpresa = Yoo.CoEmpresa, CoModulo = Enu.Tipo.Empresa.AreaEstudio });


            ViewBag.ActivePage = EnuBogaExt.ActivePage.Service.Index;
            return View();
        }

        public IActionResult GetById(ServicioEmpresaModel c)
        {
            IEnumerable<ServicioEmpresaModel> ServicioEmpresaCol = _servicioService.GetAllList(c);
            IEnumerable<ServicioEmpresaPadreModel> ServicioEmpresaPadreCol = ServicioEmpresaCol.GroupBy(x => new { x.CoServicioPadre, x.NoServicioPadre, x.NuOrden })
                       .Select(y => new ServicioEmpresaPadreModel()
                       {
                           NuOrden = y.Key.NuOrden,
                           CoServicioPadre = y.Key.CoServicioPadre,
                           NoServicioPadre = y.Key.NoServicioPadre,
                           ServicioEmpresaCol = y.ToList()
                       }
                       );



            c = _servicioService.GetById(c);
            Tuple<ServicioEmpresaModel, IEnumerable<ServicioEmpresaPadreModel>> tuple = new Tuple<ServicioEmpresaModel, IEnumerable<ServicioEmpresaPadreModel>>(c, ServicioEmpresaPadreCol);

            ViewBag.ActivePage = EnuBogaExt.ActivePage.Service.Index;
            return View(tuple);
        }


        public IActionResult GetAll(ServicioEmpresaModel c)
        {
            IEnumerable<TipoModel> CategoriaColAll = _tipoService.GetAllHijo(new TipoModel() { CoEmpresa = Yoo.CoEmpresa, CoModulo = EnuSeguridad.CoModulo.MaestroAdministardor, CoGrupo = EnuTipo.Empresa.Servicio.CoGrupo });
            IEnumerable<TipoPadreModel> CategoriaCol = CategoriaColAll.GroupBy(x => new { x.CoTipo, x.NoTipo, x.NuOrden })
                        .Select(y => new TipoPadreModel()
                        {
                            NuOrden = y.Key.NuOrden,
                            CoTipo = y.Key.CoTipo,
                            NoTipo = y.Key.NoTipo,
                            TipoCol = y.ToList()
                        }
                        );




            //ViewBag.ActivePage = EnuBogaExt.ActivePage.Service.Index;
            return View(CategoriaCol);
        }




    }
}
