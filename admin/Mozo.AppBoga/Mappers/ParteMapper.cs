using Mozo.Comun.Helper.Global;
using Mozo.Entity.Boga;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class ParteMapper
    {
        public static ParteEntity Map(ParteModel dto)
        {
            return new ParteEntity()
            {
                CoExpediente = dto.CoExpediente,
                CoParte = dto.CoParte,
                CoTipoParte = dto.CoTipoParte,
                NuOrden = dto.NuOrden,
                CoPersona = dto.CoPersona,
                NoTipoParte = dto.NoTipoParte,
                NoParte = dto.NoParte,
            }.SetValueDefault(dto);
        }

        public static ParteModel Map(ParteEntity dto)
        {
            return dto == null ? null : new ParteModel()
            {
                CoExpediente = dto.CoExpediente,
                CoParte = dto.CoParte,
                CoTipoParte = dto.CoTipoParte,
                NuOrden = dto.NuOrden,
                CoPersona = dto.CoPersona,
                NoTipoParte = dto.NoTipoParte,
                NoParte = dto.NoParte,
            }.SetValueDefault(dto);
        }


    }
}