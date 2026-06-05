using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {

        public async Task<SelectList> Maestro_Persona_GetAllActivo(IMemoryCache _cache, PersonaModel c)
        {
            IEnumerable<PersonaModel> r = null;
            if (_cache.TryGetValue("Maestro_Persona_GetAllActivo" + c.CoEmpresa + c.CoTipoPersona, out IEnumerable<PersonaModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<PersonaModel>>("Maestro/PersonaApi/GetAllActivo", c);
                _cache.Set("Maestro_Persona_GetAllActivo" + c.CoEmpresa + c.CoTipoPersona, r);
            }
            SelectList List2 = new SelectList(r, "CoPersona", "NoNombreCompleto");            
            return List2;
        }


    }
}
