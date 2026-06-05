using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class PaginaMapper
    {

        public static PaginaEntity Map(PaginaModel dto)
        {
            return new PaginaEntity()
            {                
                CoPersona = dto.CoPersona,
                CoPagina = dto.CoPagina,
               
                CoMenu = dto.CoMenu,
                CoPaginaPadre = dto.CoPaginaPadre,
                CoArea = dto.CoArea,
                
                NoMenu = dto.NoMenu,
               
                NoControlador = dto.NoControlador,
                NoAccion = dto.NoAccion,
                
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoArea = dto.NoArea,
                CoModulo = dto.CoModulo,
                CoTipoPagina = dto.CoTipoPagina,
                NoOpcion = dto.NoOpcion,
                NuOrden = dto.NuOrden,
                TxDescripcion = dto.TxDescripcion,
                NoParametro = dto.NoParametro,


            }.SetValueDefault(dto);
        }

        public static PaginaModel Map(PaginaEntity dto)
        {
            return dto == null ? null : new PaginaModel()
            {               
                CoPersona = dto.CoPersona,
                CoPagina = dto.CoPagina,
                CoModulo = dto.CoModulo,
                CoMenu = dto.CoMenu,
                CoPaginaPadre = dto.CoPaginaPadre,
                CoArea = dto.CoArea,
                NoModulo = dto.NoModulo,
                NoMenu = dto.NoMenu,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoControlador = dto.NoControlador,
                NoAccion = dto.NoAccion,
                NoArea = dto.NoArea,
                NoOpcion = dto.NoOpcion,
                NuOrden = dto.NuOrden,
                TxDescripcion = dto.TxDescripcion,
                NoParametro = dto.NoParametro,
                CoTipoPagina = dto.CoTipoPagina,

                //*Begin Login*//
                CoEmpresa = dto.CoEmpresa,
                CoUsuarioLogin = dto.CoUsuarioLogin,
                CoEstReg = dto.CoEstReg,
                FlSitReg = dto.FlSitReg,
                //*End Login*//

            }.SetValueDefault(dto);
        }

    }
}
