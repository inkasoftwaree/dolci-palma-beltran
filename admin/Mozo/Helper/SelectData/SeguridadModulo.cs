using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Model.Seguridad;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {
        public async Task<SelectList> Seguridad_Modulo_GetAllActivoSinArea(IMemoryCache _cache)
        {
            IEnumerable<ModuloModel> r = null;
            if (_cache.TryGetValue("Seguridad_Modulo_GetAllActivoSinArea", out IEnumerable<ModuloModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<ModuloModel>>("Seguridad/ModuloApi/GetAllActivoSinArea", new ModuloModel());
                _cache.Set("Seguridad_Modulo_GetAllActivoSinArea", r);
            }
            SelectList List2 = new SelectList(r, "CoModulo", "NoModulo");
            return List2;
        }

        public async Task<SelectList> Seguridad_Modulo_GetAllActivo(IMemoryCache _cache)
        {
            IEnumerable<ModuloModel> r = null;
            if (_cache.TryGetValue("Seguridad_Modulo_GetAllActivo", out IEnumerable<ModuloModel> List))
            {
                r = List;
            }
            else {
                r = await ListAsync<IEnumerable<ModuloModel>>("Seguridad/ModuloApi/GetAllActivo", new ModuloModel());
                _cache.Set("Seguridad_Modulo_GetAllActivo", r);
            }            
            SelectList List2 = new SelectList(r, "CoModulo", "NoArea");
            return List2;
        }


    }
}
