using Microsoft.AspNetCore.Mvc.Rendering;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Helper
{
    public partial class BaseController
    {

        public async Task<SelectList> Seguridad_EmpresaModulo_GetAllActivo(IMemoryCache _cache, EmpresaModuloModel c)
        {
            IEnumerable<EmpresaModuloModel> r = null;
            if (_cache.TryGetValue("Seguridad_EmpresaModulo_GetAllActivo" + c.CoEmpresa , out IEnumerable<EmpresaModuloModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<EmpresaModuloModel>>("Seguridad/EmpresaModuloApi/GetAllActivo", c);
                _cache.Set("Seguridad_EmpresaModulo_GetAllActivo" + c.CoEmpresa , r);
            }
            SelectList List2 = new SelectList(r, "CoModulo", "NoModulo");
            return List2;
        }
    }
}
