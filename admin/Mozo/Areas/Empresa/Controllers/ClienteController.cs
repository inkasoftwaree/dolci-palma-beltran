using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Empresa;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Areas.Empresa.Controllers
{
    [Area("Empresa")]
    public class ClienteController : BaseController
    {
        private readonly ILogger<ClienteController> _logger;
        public ClienteController(
              IHttpClientFactory _httpClientFactory
            , ILogger<ClienteController> logger) : base(_httpClientFactory)
        {
            _logger = logger;
        }

        public IActionResult Index(ClienteModel c)
        {
            return View(c);
        }

        public async Task<IActionResult> GetById(ClienteModel c)
        {
            c = await OneAsync<ClienteModel>("Empresa/ClienteApi/GetById", c);

            Tuple<ClienteModel, CtlUpload> Modelo = new Tuple<ClienteModel, CtlUpload>(
             c,
             await FileUpload(new CtlUpload()
             {
                 TxEndProcessFunction = "cliente.loadImage",
                 TipoArchivo = EnuTipoGeneral.FormatoArchivo.Empresa.ClienteImagen,
                 TxImageName = "ImgClienteOne",
                 Data = Html2.Codigo(new { CoEmpresa = c.CoEmpresa, CoCliente = c.CoCliente })
             })

          );
         
            return PartialView(Modelo);
        }

        public async Task<IActionResult> GetAll(ClienteModel c)
        {
            IEnumerable<ClienteModel> r = await ListAsync<IEnumerable<ClienteModel>>("Empresa/ClienteApi/GetAll", c);
            return PartialView(r.Paging(c.PageIndex));
        }

    }
}
