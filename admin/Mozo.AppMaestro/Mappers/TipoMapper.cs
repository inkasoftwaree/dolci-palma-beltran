using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class TipoMapper
    {

        public static TipoEntity Map(TipoModel dto)
        {          
            return dto == null ? null : new TipoEntity()
            {
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoTipo = dto.CoTipo,
                NoGrupo = dto.NoGrupo,
                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                NoIcono = dto.NoIcono,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,
                CoGrupoPadre = dto.CoGrupoPadre,
                CoTipoPadre = dto.CoTipoPadre,
                QtHijo = dto.QtHijo,

                NuSubOrden = dto.NuSubOrden,
                CoSubTipo = dto.CoSubTipo,
                NoSubTipo = dto.NoSubTipo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,

             
            }.SetValueDefault(dto);
        }

        public static TipoModel Map(TipoEntity dto)
        {      
            return dto == null ? null : new TipoModel()
            {                
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoTipo = dto.CoTipo,
                NoGrupo = dto.NoGrupo,
                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                NoIcono = dto.NoIcono,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,
                CoGrupoPadre = dto.CoGrupoPadre,
                CoTipoPadre = dto.CoTipoPadre,
                QtHijo = dto.QtHijo,

                NuSubOrden = dto.NuSubOrden,
                CoSubTipo = dto.CoSubTipo,
                NoSubTipo = dto.NoSubTipo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,

            }.SetValueDefault(dto);
        }

    }
}
