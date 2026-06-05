using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class ModuloUsuarioMapper
    {

        public static ModuloUsuarioEntity Map(ModuloUsuarioModel dto)
        {
            return new ModuloUsuarioEntity()
            {

                CoModuloUsuario = dto.CoModuloUsuario,
                CoModulo = dto.CoModulo,
                CoPersona = dto.CoPersona,
                CoPerfil = dto.CoPerfil,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoPerfil = dto.NoPerfil,
                FeExpiracion = dto.FeExpiracion.FechaBd(),
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                TxConfiguracion = dto.TxConfiguracion,
                NuOrden = dto.NuOrden,
                NoIcono = dto.NoIcono,


            }.SetValueDefault(dto);
        }

        public static ModuloUsuarioModel Map(ModuloUsuarioEntity dto)
        {
            return dto == null ? null : new ModuloUsuarioModel()
            {
                CoModuloUsuario = dto.CoModuloUsuario,
              
                CoPersona = dto.CoPersona,
                CoPerfil = dto.CoPerfil,
               
                NoPerfil = dto.NoPerfil,
                FeExpiracion = dto.FeExpiracion,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                TxConfiguracion = dto.TxConfiguracion,
                NuOrden = dto.NuOrden,
                NoIcono = dto.NoIcono,

               
            }.SetValueDefault(dto);
        }

    }
}
