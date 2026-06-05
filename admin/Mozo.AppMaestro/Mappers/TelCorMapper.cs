using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class TelCorMapper
    {

        public static TelCorEntity Map(TelCorModel dto)
        {          
            return dto == null ? null : new TelCorEntity()
            {
                CoTelCor = dto.CoTelCor,
                CoPersona = dto.CoPersona,
                CoTipoTelCor = dto.CoTipoTelCor,

                NoTipoTelCor = dto.NoTipoTelCor,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,



            }.SetValueDefault(dto);
        }

        public static TelCorModel Map(TelCorEntity dto)
        {          
            return dto == null ? null : new TelCorModel()
            {
                CoTelCor = dto.CoTelCor,
                CoPersona = dto.CoPersona,
                CoTipoTelCor = dto.CoTipoTelCor,

                NoTipoTelCor = dto.NoTipoTelCor,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,


            }.SetValueDefault(dto);
        }

    }
}
