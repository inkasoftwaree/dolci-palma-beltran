using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {
        public async Task<SelectList> Maestro_Empresa_GetAllActivo(IMemoryCache _cache)
        {
            IEnumerable<EmpresaModel> r = null;
            if (_cache.TryGetValue("Maestro_Empresa_GetAllActivo", out IEnumerable<EmpresaModel> List))
            {
                r = List;
            }
            else {
                r = await ListAsync<IEnumerable<EmpresaModel>>("Maestro/EmpresaApi/GetAllActivo", new EmpresaModel(), Security.Anonymous);
                _cache.Set("Maestro_Empresa_GetAllActivo", r);
            }
            SelectList List2 = new SelectList(r, "CoEmpresa", "NoEmpresa");
            return List2;
        }
    }
}