using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class PerfilPrivilegioMapper
    {

        public static PerfilPrivilegioEntity Map(PerfilPrivilegioModel dto)
        {
            return new PerfilPrivilegioEntity()
            {
                CoModulo = dto.CoModulo,
                CoPerfil = dto.CoPerfil,
                CoMenu = dto.CoMenu,
                CoPagina = dto.CoPagina,
                CoPaginaPadre = dto.CoPaginaPadre,

               
            }.SetValueDefault(dto); ;
        }

        public static PerfilPrivilegioModel Map(PerfilPrivilegioEntity dto)
        {
            return dto == null ? null : new PerfilPrivilegioModel()
            {
                CoModulo = dto.CoModulo,
                CoPerfil = dto.CoPerfil,
                CoMenu = dto.CoMenu,
                CoPagina = dto.CoPagina,
                CoPaginaPadre = dto.CoPaginaPadre,

             

            }.SetValueDefault(dto); ;
        }

    }
}
