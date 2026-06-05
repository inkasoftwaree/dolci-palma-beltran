using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;

namespace Mozo.AppEmpresa.Mappers
{
    public static class TipoMapper
    {

        public static TipoEntity Map(TipoModel dto)
        {
            if (dto == null) { return null; }
            return new TipoEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoSubCoGrupo = dto.CoSubCoGrupo,
                CoTipo = dto.CoTipo,
                CoSubTipo = dto.CoSubTipo,
                NoTipo = dto.NoTipo,
                NoSubTipo = dto.NoSubTipo,
                NoSigla = dto.NoSigla,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,
                NuSubOrden = dto.NuSubOrden,
                NoIcono = dto.NoIcono,

                CoEstReg = dto.CoEstReg,





            };
        }

        public static TipoModel Map(TipoEntity dto)
        {
            if (dto == null) { return null; }
            return new TipoModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoSubCoGrupo = dto.CoSubCoGrupo,
                CoTipo = dto.CoTipo,
                CoSubTipo = dto.CoSubTipo,
                NoTipo = dto.NoTipo,
                NoSubTipo = dto.NoSubTipo,
                NoSigla = dto.NoSigla,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                NuOrden = dto.NuOrden,
                NuSubOrden = dto.NuSubOrden,
                NoIcono = dto.NoIcono,

                CoEstReg = dto.CoEstReg,

            };
        }

    }
}
