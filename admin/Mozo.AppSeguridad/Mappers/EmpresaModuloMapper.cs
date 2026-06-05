using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class EmpresaModuloMapper
    {

        public static EmpresaModuloEntity Map(EmpresaModuloModel dto)
        {
            return new EmpresaModuloEntity()
            {

                CoModulo = dto.CoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoModulo = dto.NoModulo,

            }.SetValueDefault(dto);
        }

        public static EmpresaModuloModel Map(EmpresaModuloEntity dto)
        {
            return dto == null ? null : new EmpresaModuloModel()
            {
                CoModulo = dto.CoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoModulo = dto.NoModulo,              


            }.SetValueDefault(dto);
        }

    }
}
