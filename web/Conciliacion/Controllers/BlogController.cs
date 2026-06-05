using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
//using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Pagination;
using Mozo.Comun.Helper.util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Boga.Controllers
{
    public class BlogController : Controller
    {
        private readonly ILogger<BlogController> _logger;


        private readonly ITipoService _tipoService;
        private readonly IBlogService _blogService;
        public BlogController(ITipoService tipoService
                            , IBlogService blogService
                            , ILogger<BlogController> logger)
        {
            _logger = logger;
            _tipoService = tipoService;
            _blogService = blogService;
        }

        public IActionResult Index(BlogModel c)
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




            IEnumerable<BlogModel> BlogCol = _blogService.GetAllLast(new BlogModel() { CoEmpresa = Yoo.CoEmpresa });
            Tuple<IEnumerable<TipoPadreModel>, IEnumerable<BlogModel>> tuple = new Tuple<IEnumerable<TipoPadreModel>, IEnumerable<BlogModel>>(CategoriaCol, BlogCol);


            ViewBag.ActivePage = EnuBogaExt.ActivePage.Blog.Index;
            return View(tuple);
        }

        public IActionResult GetAll(BlogModel c)
        {
            c.NuPageSize = 3;
            c.CoEmpresa = Yoo.CoEmpresa;

            List<BlogModel> BlogCol = _blogService.GetAll(c).ToList();
            BlogCol.Sort(new Sorter<BlogModel>("FeCre DESC"));


            if (BlogCol.Count() > 0)
            {
                c.NuRow = BlogCol[0].NuRow;
            }

            BogaPagin.Paging(c.NuPageSize ?? default, c.NuRow ?? default, c.NuPageIndex ?? default);
            return View(BlogCol);
        }

        public IActionResult GetById(BlogModel c)
        {
            c = _blogService.GetById(new BlogModel() { CoEmpresa = Yoo.CoEmpresa, CoBlog = c.CoBlog });
            ViewBag.ActivePage = EnuBogaExt.ActivePage.Blog.Index;

            return View(c);
        }

    }
}
