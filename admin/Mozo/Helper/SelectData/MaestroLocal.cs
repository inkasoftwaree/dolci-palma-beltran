using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {
        public async Task<SelectList> Maestro_Local_GetAllActivo(IMemoryCache _cache)
        {
            IEnumerable<LocalModel> r = null;
            if (_cache.TryGetValue("Maestro_Local_GetAllActivo", out IEnumerable<LocalModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<LocalModel>>("Maestro/LocalApi/GetAllActivo", new LocalModel());
                _cache.Set("Maestro_Local_GetAllActivo", r);
            }           
            SelectList List2= new SelectList(r, "CoLocal", "NoLocal");
            return List2;
        }


    }

}


