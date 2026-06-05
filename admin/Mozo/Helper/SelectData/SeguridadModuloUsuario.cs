using Microsoft.AspNetCore.Mvc.Rendering;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Helper
{
    public partial class BaseController
    {
        public async Task<SelectList> Seguridad_ModuloUsuario_GetAllModulo(IMemoryCache _cache, ModuloUsuarioModel c, string CoPersona = null)
        {
            IEnumerable<ModuloUsuarioModel> r = null;
            if (_cache.TryGetValue("Seguridad_ModuloUsuario_GetAllModulo" + c.CoEmpresa + c.CoModulo, out IEnumerable<ModuloUsuarioModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<ModuloUsuarioModel>>("Seguridad/ModuloUsuarioApi/GetAllModulo", c);
                _cache.Set("Seguridad_ModuloUsuario_GetAllModulo" + c.CoEmpresa + c.CoModulo, r);
            }          
            SelectList List2 = new SelectList(r, "CoPersona", "NoNombreCompleto", CoPersona);
            return List2;

        }







    }
}
