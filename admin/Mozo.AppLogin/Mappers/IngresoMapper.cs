using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppLogin.Mappers
{
    public static class IngresoMapper
    {

        public static IngresoEntity Map(IngresoModel dto)
        {
            return new IngresoEntity()
            {
                CoIngreso = dto.CoIngreso,
                CoPersona = dto.CoPersona,
                CoPermiso = dto.CoPermiso,
                FeUtcIngreso = dto.FeUtcIngreso,
                FeUtcSalida = dto.FeUtcSalida,
                NoIp = dto.NoIp,
                NoRefreshToken = dto.NoRefreshToken,


            }.SetValueDefault(dto);
        }

        public static IngresoModel Map(IngresoEntity dto)
        {
            return dto == null ? null : new IngresoModel()
            {
                CoIngreso = dto.CoIngreso,
                CoPersona = dto.CoPersona,
                CoPermiso = dto.CoPermiso,
                FeUtcIngreso = dto.FeUtcIngreso,
                FeUtcSalida = dto.FeUtcSalida,
                NoIp = dto.NoIp,
                NoRefreshToken = dto.NoRefreshToken,

            }.SetValueDefault(dto);
        }

    }
}
