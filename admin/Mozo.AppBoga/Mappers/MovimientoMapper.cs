using Mozo.Comun.Helper.Global;
using Mozo.Entity.Boga;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class MovimientoMapper
    {
        public static MovimientoEntity Map(MovimientoModel dto)
        {
            return new MovimientoEntity()
            {               
                CoMovimiento = dto.CoMovimiento,
                CoCuenta = dto.CoCuenta,
                CoExpediente = dto.CoExpediente,
                CoCategoria = dto.CoCategoria,
                CoSubCategoria = dto.CoSubCategoria,
                CoAreaAnterior = dto.CoAreaAnterior,
                CoResponsableAnterior = dto.CoResponsableAnterior,
                CoProveedor = dto.CoProveedor,
                CoAreaActual = dto.CoAreaActual,
                CoTipoMovimiento = dto.CoTipoMovimiento,
                CoResponsableActual = dto.CoResponsableActual,
                FeMovimiento = dto.FeMovimiento,
                TxDescripcion = dto.TxDescripcion,
                SsMonto = dto.SsMonto,
                FlPrestamo = dto.FlPrestamo,
                FeDevolucion = dto.FeDevolucion,
                FlTraspaso = dto.FlTraspaso,
                CoBeneficiario = dto.CoBeneficiario,
                SsMontoDevolucion = dto.SsMontoDevolucion,

            }.SetValueDefault(dto);
        }

        public static MovimientoModel Map(MovimientoEntity dto)
        {
            return dto == null ? null : new MovimientoModel()
            {               
                CoMovimiento = dto.CoMovimiento,
                CoCuenta = dto.CoCuenta,
                CoExpediente = dto.CoExpediente,
                CoCategoria = dto.CoCategoria,
                CoSubCategoria = dto.CoSubCategoria,
                CoAreaAnterior = dto.CoAreaAnterior,
                CoResponsableAnterior = dto.CoResponsableAnterior,
                CoProveedor = dto.CoProveedor,
                CoAreaActual = dto.CoAreaActual,
                CoTipoMovimiento = dto.CoTipoMovimiento,
                CoResponsableActual = dto.CoResponsableActual,
                FeMovimiento = dto.FeMovimiento,
                TxDescripcion = dto.TxDescripcion,
                SsMonto = dto.SsMonto,
                FlPrestamo = dto.FlPrestamo,
                FeDevolucion = dto.FeDevolucion,
                FlTraspaso = dto.FlTraspaso,
                CoBeneficiario = dto.CoBeneficiario,
                SsMontoDevolucion = dto.SsMontoDevolucion,

            }.SetValueDefault(dto);
        }


    }
}