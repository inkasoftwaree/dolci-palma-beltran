using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class LocalMapper
    {

        public static LocalEntity Map(LocalModel dto)
        {
            return new LocalEntity()
            {              
                CoLocal = dto.CoLocal,
                NoLocal = dto.NoLocal,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,

                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

            
            }.SetValueDefault(dto);
        }

        public static LocalModel Map(LocalEntity dto)
        {
            return dto == null ? null : new LocalModel()
            {              
                CoLocal = dto.CoLocal,
                NoLocal = dto.NoLocal,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,

                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

            }.SetValueDefault(dto);
        }

    }
}
