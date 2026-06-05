using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppSeguridad.Mappers
{
    public static class ServicioWebMapper
    {

        public static ServicioWebEntity Map(ServicioWebModel dto)
        {
            return new ServicioWebEntity()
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

        public static ServicioWebModel Map(ServicioWebEntity dto)
        {
            return dto == null ? null : new ServicioWebModel()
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


            }.SetValueDefault(dto); ;
        }

    }
}
