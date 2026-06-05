using Mozo.Comun.Helper.Global;
using Mozo.Entity.Boga;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class ExpedienteMapper
    {

        public static ExpedienteEntity Map(ExpedienteModel dto)
        {
            return new ExpedienteEntity()
            {               
                CoExpediente = dto.CoExpediente,
                CoMateria = dto.CoMateria,
                CoSubMateria = dto.CoSubMateria,
                NuExpediente = dto.NuExpediente,
                NuAnno = dto.NuAnno,
                FeExpediente = dto.FeExpediente.FechaBd(),

                TxDescripcion = dto.TxDescripcion,
                CoEstado = dto.CoEstado,
                CoArea = dto.CoArea,
                CoResponsable = dto.CoResponsable,
                FlVisualiza = dto.FlVisualiza,
                NoMateria = dto.NoMateria,
                NoSubMateria = dto.NoSubMateria,
                NoEstado = dto.NoEstado,
                NoArea = dto.NoArea,
                NoAreaSigla = dto.NoAreaSigla,
                NoResponsable = dto.NoResponsable,

             
            }.SetValueDefault(dto);
        }

        public static ExpedienteModel Map(ExpedienteEntity dto)
        {
            return dto == null ? null : new ExpedienteModel()
            {               
                CoExpediente = dto.CoExpediente,
                CoMateria = dto.CoMateria,
                CoSubMateria = dto.CoSubMateria,
                NuExpediente = dto.NuExpediente,
                NuAnno = dto.NuAnno,
                FeExpediente = dto.FeExpediente,
                TxDescripcion = dto.TxDescripcion,
                CoEstado = dto.CoEstado,
                CoArea = dto.CoArea,
                CoResponsable = dto.CoResponsable,
                FlVisualiza = dto.FlVisualiza,
                NoMateria = dto.NoMateria,
                NoSubMateria = dto.NoSubMateria,
                NoEstado = dto.NoEstado,
                NoArea = dto.NoArea,
                NoAreaSigla = dto.NoAreaSigla,
                NoResponsable = dto.NoResponsable,

            }.SetValueDefault(dto);
        }


    }
}