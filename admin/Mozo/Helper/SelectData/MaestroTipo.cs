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
        public async Task<SelectList> Maestro_Tipo_GetAllHijoActivo(IMemoryCache _cache, TipoModel c, string CoTipo = null)
        {
            IEnumerable<TipoModel> r = null;
            if (_cache.TryGetValue("Maestro_Tipo_GetAllHijoActivo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAllHijoActivo", c);
                _cache.Set("Maestro_Tipo_GetAllHijoActivo" + c.CoEmpresa + c.CoGrupo, r);
            }
            SelectList List2 = new SelectList(r, "CoTipo", "NoTipo", CoTipo);
            return List2;
        }


        public async Task<SelectList> Maestro_Tipo_GetAllHijoActivoXGrupo(IMemoryCache _cache, TipoModel c, string CoTipo = null)
        {
            IEnumerable<TipoModel> r = null;
            if (_cache.TryGetValue("Maestro_Tipo_GetAllHijoActivoXGrupo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAllHijoActivoXGrupo", c);
                _cache.Set("Maestro_Tipo_GetAllHijoActivoXGrupo" + c.CoEmpresa + c.CoGrupo, r);
            }          
            SelectList List2 = new SelectList(r, "CoSubTipo", "NoSubTipo", CoTipo, "NoTipo");
            return List2;
        }

        public async Task<SelectList> Maestro_Tipo_GetAllActivo(IMemoryCache _cache, TipoModel c, string CoTipo = null, int CoTipoIncluye = 0, int FlSigla = 0)
        {
            IEnumerable<TipoModel> r = null;
            if (_cache.TryGetValue("Maestro_Tipo_GetAllActivo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAllActivo", c);
                if (CoTipoIncluye > 0)
                {
                    r = r.Where(x => x.NoSigla.Contains(CoTipoIncluye.ToString()));
                }
                _cache.Set("Maestro_Tipo_GetAllActivo" + c.CoEmpresa + c.CoGrupo, r);
            }
            SelectList List2 = new SelectList(r, "CoTipo", FlSigla == 0 ? "NoTipo" : "NoSigla", CoTipo);
            return List2;
        }


        public async Task<SelectList> Maestro_Tipo_GetAllGrupo(IMemoryCache _cache, TipoModel c, string CoTipo = null)
        {
            IEnumerable<TipoModel> r = null;
            if (_cache.TryGetValue("Maestro_Tipo_GetAllGrupo" + c.CoEmpresa + c.CoGrupo, out IEnumerable<TipoModel> List))
            {
                r = List;
            }
            else
            {
                r = await ListAsync<IEnumerable<TipoModel>>("Maestro/TipoApi/GetAllGrupo", c);
                _cache.Set("Maestro_Tipo_GetAllGrupo" + c.CoEmpresa + c.CoGrupo, r);
            }
            SelectList List2 = new SelectList(r, "CoTipo", "TxDescripcion", CoTipo);
            return List2;
        }


    }

}


