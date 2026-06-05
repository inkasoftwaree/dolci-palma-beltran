using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class PaginaFlotanteMapper
    {

        public static PaginaFlotanteEntity Map(PaginaFlotanteModel dto)
        {
            return new PaginaFlotanteEntity()
            {              
                CoPagina = dto.CoPagina,
                CoPersona = dto.CoPersona,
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



            }.SetValueDefault(dto);
        }

        public static PaginaFlotanteModel Map(PaginaFlotanteEntity dto)
        {
            return dto == null ? null : new PaginaFlotanteModel()
            {               
                CoPagina = dto.CoPagina,
                CoPersona = dto.CoPersona,
                
                CoMenu = dto.CoMenu,
                CoPaginaPadre = dto.CoPaginaPadre,
                CoArea = dto.CoArea,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoArea = dto.NoArea,
                NoMenu = dto.NoMenu,
               
                NoControlador = dto.NoControlador,
                NoAccion = dto.NoAccion,
                
                NoOpcion = dto.NoOpcion,
                NuOrden = dto.NuOrden,
                TxDescripcion = dto.TxDescripcion,
                NoParametro = dto.NoParametro,
                CoTipoPagina = dto.CoTipoPagina,


            }.SetValueDefault(dto);
        }

    }
}
