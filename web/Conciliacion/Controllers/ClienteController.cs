using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Enu;
using System.Collections.Generic;

namespace Boga.Controllers
{

    public class ClienteController : Controller
    {
        private readonly IClienteService _clienteService;
        private readonly ILogger<ClienteController> _logger;
        public ClienteController(IClienteService clienteService, ILogger<ClienteController> logger)
        {
            _clienteService = clienteService;
            _logger = logger;
        }

        public IActionResult Index(ClienteModel c)
        {
            return View(c);
        }

        public IActionResult GetById(ClienteModel c)
        {
            if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
            }
            else if (c.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                c = _clienteService.GetById(c);
                c.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            return PartialView(c);
        }

        public IActionResult GetAll(ClienteModel c)
        {
            IEnumerable<ClienteModel> r = _clienteService.GetAll(c);
            return PartialView(r);
        }

    }
}
