using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class TipoGeneralMapper
    {

        public static TipoGeneralEntity Map(TipoGeneralModel dto)
        {           
            return dto == null ? null : new TipoGeneralEntity()
            {
                CoGrupo = dto.CoGrupo,
                CoModulo = dto.CoModulo,
                CoTipo = dto.CoTipo,
                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,

            }.SetValueDefault(dto);
        }

        public static TipoGeneralModel Map(TipoGeneralEntity dto)
        {            
            return dto == null ? null : new TipoGeneralModel()
            {
                CoGrupo = dto.CoGrupo,
                CoModulo = dto.CoModulo,
                CoTipo = dto.CoTipo,

                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,

            }.SetValueDefault(dto);
        }

    }
}
