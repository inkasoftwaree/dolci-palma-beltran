using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;

namespace Mozo.AppEmpresa.Mappers
{
    public static class TelCorMapper
    {

        public static TelCorEntity Map(TelCorModel dto)
        {
            if (dto == null) { return null; }
            return new TelCorEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoTelCor = dto.CoTelCor,
                CoPersona = dto.CoPersona,
                CoTipoTelCor = dto.CoTipoTelCor,

                NoTipoTelCor = dto.NoTipoTelCor,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,


                CoEstReg = dto.CoEstReg,




            };
        }

        public static TelCorModel Map(TelCorEntity dto)
        {
            if (dto == null) { return null; }
            return new TelCorModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoTelCor = dto.CoTelCor,
                CoPersona = dto.CoPersona,
                CoTipoTelCor = dto.CoTipoTelCor,

                NoTipoTelCor = dto.NoTipoTelCor,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,


                CoEstReg = dto.CoEstReg


            };
        }

    }
}
