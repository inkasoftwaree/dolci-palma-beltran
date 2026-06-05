using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Boga.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IPreguntaService _preguntaService;
        private readonly IEmpresaService _empresaService;
        private readonly IHorarioService _horarioService;
        private readonly IBlogService _blogService;
        private readonly IClienteService _clienteService;
        private readonly IServicioEmpresaService _servicioService;
        private readonly IBandejaEntradaService _bandejaEntradaService;
        public HomeController(ILogger<HomeController> logger
                            , IPreguntaService preguntaService
                            , IEmpresaService empresaService
                            , IHorarioService horarioService
                            , IBlogService blogService
                            , IClienteService clienteService
                            , IServicioEmpresaService servicioService
                            , IBandejaEntradaService bandejaEntradaService

            )
        {
            _logger = logger;
            _preguntaService = preguntaService;
            _empresaService = empresaService;
            _horarioService = horarioService;
            _blogService = blogService;
            _clienteService = clienteService;
            _servicioService = servicioService;
            _bandejaEntradaService = bandejaEntradaService;
        }

        public IActionResult Index()
        {

            SessionModel Session = new SessionModel();
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory());
            builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfigurationRoot configuration = builder.Build();

            IConfigurationSection d = configuration.GetSection("AppSettings");
            Session.CoEmpresa = d.GetSection("CoEmpresa").Value.Num();

            EmpresaModel Empresa = _empresaService.GetById(new EmpresaModel() { CoEmpresa = Session.CoEmpresa });

            if (Empresa != null)
            {
                Session.NoEmpresa = Empresa.NoEmpresa;
                Session.NoTelefono = Empresa.NoTelefono;
                Session.NoCelular = Empresa.NoCelular;
                Session.NoUrl = Empresa.NoUrl;
                Session.NoUrlFacebook = Empresa.NoUrlFacebook;
                Session.NoUrlLinkedLn = Empresa.NoUrlLinkedLn;
                Session.NoUrlTwitter = Empresa.NoUrlTwitter;
                Session.NoUrlYoutube = Empresa.NoUrlYoutube;
            }

            Yoo.Yo(Session);

            IEnumerable<BlogModel> BlogCol = _blogService.GetAllLast(new BlogModel() { CoEmpresa = Yoo.CoEmpresa });
            IEnumerable<ClienteModel> ClienteCol = _clienteService.GetAll(new ClienteModel() { CoEmpresa = Yoo.CoEmpresa });

            Tuple<IEnumerable<BlogModel>, IEnumerable<ClienteModel>> tuple = new Tuple<IEnumerable<BlogModel>, IEnumerable<ClienteModel>>(BlogCol, ClienteCol);





            ViewBag.ActivePage = EnuBogaExt.ActivePage.Home.Index;
            return View(tuple);
        }

        public IActionResult About()
        {
            EmpresaModel Empresa = _empresaService.GetById(new EmpresaModel() { CoEmpresa = Yoo.CoEmpresa });
            ViewBag.ActivePage = EnuBogaExt.ActivePage.Home.About;
            return View(Empresa);
        }
        public IActionResult Contact()
        {


            EmpresaModel Empresa = _empresaService.GetById(new EmpresaModel() { CoEmpresa = Yoo.CoEmpresa });

            Empresa.HorarioCol = _horarioService.GetAll(new HorarioModel() { CoEmpresa = Yoo.CoEmpresa }).ToList();




            ViewBag.ActivePage = EnuBogaExt.ActivePage.Home.Contact;
            return View(Empresa);
        }


        //public IActionResult Insert(BandejaEntradaModel c)
        //{
        //    c.CoEmpresa = Yoo.CoEmpresa;
        //    c.NoAsunto = "Consulta externa";
        //    _bandejaEntradaService.Insert(c);
        //    return RedirectToAction("Contact", "Home");
        //}

        public IActionResult Faq()
        {
            IEnumerable<PreguntaModel> PreguntaCol = _preguntaService.GetAll(new PreguntaModel() { CoEmpresa = Yoo.CoEmpresa });

            ViewBag.ActivePage = EnuBogaExt.ActivePage.Home.Faq;
            return View(PreguntaCol);
        }

    }
}
