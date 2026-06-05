using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class SubPaginaMapper
    {

        public static SubPaginaEntity Map(SubPaginaModel dto)
        {
            return new SubPaginaEntity()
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

               

            }.SetValueDefault(dto); 
        }

        public static SubPaginaModel Map(SubPaginaEntity dto)
        {
            return dto == null ? null : new SubPaginaModel()
            {
                CoPersona = dto.CoPersona,
                CoPagina = dto.CoPagina,
               
                CoMenu = dto.CoMenu,
                CoPaginaPadre = dto.CoPaginaPadre,
                CoArea = dto.CoArea,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoArea = dto.NoArea,
                CoTipoPagina = dto.CoTipoPagina,
                NoMenu = dto.NoMenu,
                
                NoControlador = dto.NoControlador,
                NoAccion = dto.NoAccion,
                
                NoOpcion = dto.NoOpcion,
                NuOrden = dto.NuOrden,
                TxDescripcion = dto.TxDescripcion,
                NoParametro = dto.NoParametro,


            }.SetValueDefault(dto);
        }

    }
}
