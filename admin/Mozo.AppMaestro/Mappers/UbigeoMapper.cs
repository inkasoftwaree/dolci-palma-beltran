using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Model;
namespace Mozo.AppMaestro.Mappers
{
    public static class UbigeoMapper
    {

        public static UbigeoEntity Map(UbigeoModel dto)
        {
            return new UbigeoEntity()
            {
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

              
            }.SetValueDefault(dto);
        }

        public static UbigeoModel Map(UbigeoEntity dto)
        {
            return dto == null ? null : new UbigeoModel()
            {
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
