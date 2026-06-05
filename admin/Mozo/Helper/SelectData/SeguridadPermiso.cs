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
        public async Task<SelectList> Seguridad_Permiso_GetAllActivo(IMemoryCache _cache, PermisoModel c)
        {
            IEnumerable<PermisoModel> r = null;
            if (_cache.TryGetValue("Seguridad_Permiso_GetAllActivo" + c.CoEmpresa, out IEnumerable<PermisoModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<PermisoModel>>("Seguridad/PermisoApi/GetAllActivo", c);
                _cache.Set("Seguridad_Permiso_GetAllActivo" + c.CoEmpresa, r);
            }
          
            SelectList List2 = new SelectList(r, "CoPersona", "NoNombreCompleto");
          
            return List2;
        }

    }
}
