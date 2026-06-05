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
        public async Task<SelectList> Seguridad_Perfil_GetAllActivo(IMemoryCache _cache, PerfilModel c)
        {
            IEnumerable<PerfilModel> r = null;
            if (_cache.TryGetValue("Seguridad_Perfil_GetAllActivo" + c.CoModulo, out IEnumerable<PerfilModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<PerfilModel>>("Seguridad/PerfilApi/GetAllActivo", c);
                _cache.Set("Seguridad_Perfil_GetAllActivo" + c.CoModulo, r);
            }          
            SelectList List2 = new SelectList(r, "CoPerfil", "NoPerfil");
            return List2;
        }


    }
}
