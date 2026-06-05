using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using Mozo.Model.Maestro;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Controllers
{
    public class CtlUploadController : BaseController
    {
        public CtlUploadController(
            IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {

        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(CtlUpload c)
        {
            TipoGeneralModel Tipo = await ListAsync<TipoGeneralModel>("Maestro/TipoGeneralApi/GetById", new TipoGeneralModel() { CoModulo = c.TipoArchivo.CoModulo, CoTipo = c.TipoArchivo.CoTipoFormato, CoGrupo = c.TipoArchivo.CoGrupo });
            if (Tipo != null)
            {
                c.TxAcceptedFormat = Tipo.NoTipo.Mayuscula();
            }

            //c.PrefixId = NumeroRandom();
            if (c.TipoArchivo.FlPreview == 1)
            {
                c.FlMultiple = 0;
            }
            c.CoSendTo = c.TipoArchivo.CoSendTo;
            //c.GetCodigoJSON = c.GetFieldJson("FormatoAceptado", "Multiple", "FlPrefijo",  "CoTipoArchivo", "CoSendTo", "FuncionFinProceso", "FlPreview");
            //data - fileupload = '@Model.JsonString' 
            //data - prefixid = '@Model.PrefixId' 
            //@Model.GetRequerido() @Model.GetFormatoAceptado() @Model.GetMultiple() />   
            return View(c);
        }

      


    }
}
