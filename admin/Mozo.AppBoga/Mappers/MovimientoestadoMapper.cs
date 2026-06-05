using Mozo.Comun.Helper.Global;
using Mozo.Entity.Boga;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class MovimientoEstadoMapper
    {
        public static MovimientoEstadoEntity Map(MovimientoEstadoModel dto)
        {
            return new MovimientoEstadoEntity()
            {               
                CoExpediente = dto.CoExpediente,
                CoMovimientoEstado = dto.CoMovimientoEstado,
                CoEstadoAnterior = dto.CoEstadoAnterior,
                CoEstadoActual = dto.CoEstadoActual,
                FeMovimientoEstado = dto.FeMovimientoEstado.FechaBd(),
                NoEstadoAnterior = dto.NoEstadoAnterior,
                NoEstadoActual = dto.NoEstadoActual,

            }.SetValueDefault(dto);
        }

        public static MovimientoEstadoModel Map(MovimientoEstadoEntity dto)
        {
            return dto == null ? null : new MovimientoEstadoModel()
            {               
                CoExpediente = dto.CoExpediente,
                CoMovimientoEstado = dto.CoMovimientoEstado,
                CoEstadoAnterior = dto.CoEstadoAnterior,
                CoEstadoActual = dto.CoEstadoActual,
                FeMovimientoEstado = dto.FeMovimientoEstado,
                NoEstadoAnterior = dto.NoEstadoAnterior,
                NoEstadoActual = dto.NoEstadoActual,

            }.SetValueDefault(dto);
        }


    }
}