using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {

        public async Task<SelectList> Maestro_TipoGeneral_GetAllActivo(IMemoryCache _cache, TipoGeneralModel c, string CoTipo = null, int FlSigla = 0)
        {
            IEnumerable<TipoGeneralModel> r = null;
            if (_cache.TryGetValue("Maestro_TipoGeneral_GetAllActivo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoGeneralModel> List))
            {
                r = List;
            }
            else {
                r = await ListAsync<IEnumerable<TipoGeneralModel>>("Maestro/TipoGeneralApi/GetAllActivo", c);
                _cache.Set("Maestro_TipoGeneral_GetAllActivo" + c.CoEmpresa + c.CoGrupo, r);
            }
            SelectList List2 = new SelectList(r, "CoTipo", FlSigla == 0 ? "NoTipo" : "NoSigla", CoTipo);           
            return List2;
        }


        public async Task<SelectList> Maestro_TipoGeneralGetAllModuloActivo(IMemoryCache _cache, TipoGeneralModel c, string CoTipo = null, int FlSigla = 0)
        {
            IEnumerable<TipoGeneralModel> r = null;
            if (_cache.TryGetValue("Maestro_TipoGeneralGetAllModuloActivo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoGeneralModel> List))
            {
                r = List;
            }
            else {
                r = await ListAsync<IEnumerable<TipoGeneralModel>>("Maestro/TipoGeneralApi/GetAllModuloActivo", c);
                _cache.Set("Maestro_TipoGeneralGetAllModuloActivo" + c.CoEmpresa + c.CoGrupo, r);
            }           
            SelectList List2 = new SelectList(r, "CoTipo", FlSigla == 0 ? "NoTipo" : "NoSigla", CoTipo);
            return List2;
        }


    }

}


