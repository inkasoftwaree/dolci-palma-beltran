using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Empresa;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class BlogMensajeController : BaseController
    {      
        private readonly ILogger<BlogMensajeController> _logger;
        public BlogMensajeController(
            IHttpClientFactory _httpClientFactory
            , ILogger<BlogMensajeController> logger) : base(_httpClientFactory)
        {
            _logger = logger;
        }

        public IActionResult Index(BlogMensajeModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(BlogMensajeModel c)
        {
            c = await OneAsync<BlogMensajeModel>("Empresa/BlogMensajeApi/GetById", c);            
            return PartialView(c);
        }

        public async Task<IActionResult> GetAll(BlogMensajeModel c)
        {
            IEnumerable<BlogMensajeModel> r = await ListAsync<IEnumerable<BlogMensajeModel>>("Empresa/BlogMensajeApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
