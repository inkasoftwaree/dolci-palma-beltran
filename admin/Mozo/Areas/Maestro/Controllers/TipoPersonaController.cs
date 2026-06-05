using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using Mozo.Model.Maestro;
using System.Threading.Tasks;
using System.Linq;

namespace Mozo.Areas.Maestro.Controllers
{
    [Area("Maestro")]
    public class TipoPersonaController : BaseController
    {        
        public TipoPersonaController(
             IHttpClientFactory _httpClientFactory
           ) : base(_httpClientFactory)
        {           
        }


        public IActionResult Index(TipoPersonaModel c)
        {
            return View(c);
        }
        public IActionResult IndexOne(TipoPersonaModel c)
        {
            return View(c);
        }
        public async Task<IActionResult> GetAll(TipoPersonaModel c)
        {
            List<TipoPersonaModel> TipoPersonaAllByEmpresa = null;
           
            if (c.CoTipoPersona > 0)
            {
                //Begin:: En caso de que se ingrese mediante la ventana flotante o modal
                TipoPersonaAllByEmpresa = await ListAsync<List<TipoPersonaModel>>("Maestro/TipoPersonaApi/GetAllByEmpresaActive", new TipoPersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona });

                TipoPersonaAllByEmpresa.RemoveAll(x => x.CoTipoPersona != c.CoTipoPersona);
                TipoPersonaAllByEmpresa.ToList().ForEach(x => x.FlDesabilitado = 1);
                //End:: En caso de que se ingrese mediante la ventana flotante o modal
            }
            else
            {
                TipoPersonaAllByEmpresa = await ListAsync<List<TipoPersonaModel>>("Maestro/TipoPersonaApi/GetAllByEmpresa", new TipoPersonaModel() { CoEmpresa = c.CoEmpresa });
                TipoPersonaAllByEmpresa.ToList().ForEach(x => x.CoPersona = c.CoPersona);

                List<TipoPersonaModel> TipoPersonaAllByEmpresaActive = await ListAsync<List<TipoPersonaModel>>("Maestro/TipoPersonaApi/GetAllByEmpresaActive", new TipoPersonaModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona });
                
                foreach (TipoPersonaModel ItemTipoPersona in TipoPersonaAllByEmpresa)
                {
                    TipoPersonaModel TipoPersona = TipoPersonaAllByEmpresaActive.Find(x => x.CoTipoPersona == ItemTipoPersona.CoTipoPersona);
                    if (TipoPersona != null)
                    {
                        ItemTipoPersona.CoEstReg = 1;
                    }
                }
            }
          


            return PartialView(TipoPersonaAllByEmpresa);

        }





    }
}