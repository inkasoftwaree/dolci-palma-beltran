using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class PerfilMapper
    {

        public static PerfilEntity Map(PerfilModel dto)
        {
            return new PerfilEntity()
            {

                CoPerfil = dto.CoPerfil,
                NoPerfil = dto.NoPerfil,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,

            }.SetValueDefault(dto); ;
        }

        public static PerfilModel Map(PerfilEntity dto)
        {
            return dto == null ? null : new PerfilModel()
            {
                CoPerfil = dto.CoPerfil,
                NoPerfil = dto.NoPerfil,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,


            }.SetValueDefault(dto); ;
        }

    }
}
