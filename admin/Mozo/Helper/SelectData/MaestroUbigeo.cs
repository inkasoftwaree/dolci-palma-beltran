using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mozo.Helper
{
    public partial class BaseController
    {


        public async Task<SelectList> Maestro_Ubigeo_GetAllDistrito(IMemoryCache _cache, UbigeoModel c, string CoDistrito = null)
        {
            IEnumerable<UbigeoModel> r = await ListAsync<IEnumerable<UbigeoModel>>("Maestro/UbigeoApi/GetAllDistrito", c);
            //if (_cache.TryGetValue("Maestro_Ubigeo_GetAllDistrito", out IEnumerable<UbigeoModel> List))
            //{
            //    r = List;
            //}
            //else
            //{
            //    r = await ListAsync<IEnumerable<UbigeoModel>>("Maestro/UbigeoApi/GetAllDistrito", c);
            //    _cache.Set("Maestro_Ubigeo_GetAllDistrito", r);
            //}
            SelectList List2 = new SelectList(r, "CoDistrito", "NoDistrito", CoDistrito);
            return List2;
        }

        public async Task<SelectList> Maestro_Ubigeo_GetAllProvincia(IMemoryCache _cache, UbigeoModel c, string CoProvincia = null)
        {
            IEnumerable<UbigeoModel> r = await ListAsync<IEnumerable<UbigeoModel>>("Maestro/UbigeoApi/GetAllProvincia", c);
            //if (_cache.TryGetValue("Maestro_Ubigeo_GetAllProvincia", out IEnumerable<UbigeoModel> List))
            //{
            //    r = List;
            //}
            //else
            //{
            //     r = await ListAsync<IEnumerable<UbigeoModel>>("Maestro/UbigeoApi/GetAllProvincia", c);
            //    _cache.Set("Maestro_Ubigeo_GetAllProvincia", r);
            //}

            SelectList List2 = new SelectList(r, "CoProvincia", "NoProvincia", CoProvincia);
            return List2;
        }


        public async Task<SelectList> Maestro_Ubigeo_GetAllDepartamento(IMemoryCache _cache, string CoDepartamento = null)
        {
            IEnumerable<UbigeoModel> r = null;
            if (_cache.TryGetValue("Maestro_Ubigeo_GetAllDepartamento", out IEnumerable<UbigeoModel> List))
            {
                r =  List;
            }
            else
            {
                r = await ListAsync<IEnumerable<UbigeoModel>>("Maestro/UbigeoApi/GetAllDepartamento", new UbigeoModel());
                r.Where(c => c.CoDepartamento.Num() > 25).ToList().ForEach(cc => cc.NoTipoDocumento = "Exterior");
                r.Where(c => c.CoDepartamento.Num() <= 25).ToList().ForEach(cc => cc.NoTipoDocumento = "Interior");
               _cache.Set("Maestro_Ubigeo_GetAllDepartamento", r);
            }
            SelectList List2 = new SelectList(r, "CoDepartamento", "NoDepartamento", CoDepartamento, "NoTipoDocumento");
            return List2;
        }



    }

}


