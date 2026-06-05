using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class MenuMapper
    {

        public static MenuEntity Map(MenuModel dto)
        {
            return new MenuEntity()
            {
                CoPersona = dto.CoPersona,
                CoMenu = dto.CoMenu,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NuOrden = dto.NuOrden,
                NoMenu = dto.NoMenu,

            }.SetValueDefault(dto);
        }

        public static MenuModel Map(MenuEntity dto)
        {
            return dto == null ? null : new MenuModel()
            {               
                CoPersona = dto.CoPersona,
                CoMenu = dto.CoMenu,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NuOrden = dto.NuOrden,
                NoMenu = dto.NoMenu,

               
            }.SetValueDefault(dto);
        }

    }
}
