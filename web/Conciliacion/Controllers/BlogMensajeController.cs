using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;
using System.Linq;

namespace Boga.Controllers
{
    public class BlogMensajeController : Controller
    {
        private readonly ILogger<BlogController> _logger;
        private readonly IBlogMensajeService _blogMensajeService;
        public BlogMensajeController(IBlogMensajeService blogMensajeService
                                    , ILogger<BlogController> logger)
        {
            _logger = logger;
            _blogMensajeService = blogMensajeService;
        }


        public IActionResult GetAll(BlogMensajeModel c)
        {
            IEnumerable<BlogMensajeModel> BlogMensajeCol = _blogMensajeService.GetAll(c);
            BlogMensajeCol = BlogMensajeCol.OrderByDescending(x => x.FeCre);
            ViewBag.ActivePage = EnuBogaExt.ActivePage.Blog.Index;
            return View(BlogMensajeCol);
        }




    }
}
