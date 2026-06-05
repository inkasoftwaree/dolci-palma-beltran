using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class HorarioMapper
    {
        public static HorarioEntity Map(HorarioModel dto)
        {
            return new HorarioEntity()
            {
                CoHorario = dto.CoHorario,
                CoDia = dto.CoDia,
                HoInicio = dto.HoInicio,
                HoFinal = dto.HoFinal,
                NoDia = dto.NoDia,

              
            }.SetValueDefault(dto);
        }

        public static HorarioModel Map(HorarioEntity dto)
        {
            return dto == null ? null : new HorarioModel()
            {
                
                CoHorario = dto.CoHorario,
                CoDia = dto.CoDia,
                HoInicio = dto.HoInicio,
                HoFinal = dto.HoFinal,

                NoDia = dto.NoDia,

               
            }.SetValueDefault(dto);
        }


    }
}