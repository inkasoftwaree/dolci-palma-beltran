using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Mappers
{
    public static class HorarioMapper
    {
        public static HorarioEntity Map(HorarioModel dto)
        {
            return new HorarioEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoHorario = dto.CoHorario,
                CoDia = dto.CoDia,
                HoInicio = dto.HoInicio,
                HoFinal = dto.HoFinal,

                NoDia = dto.NoDia,

            };
        }

        public static HorarioModel Map(HorarioEntity dto)
        {
            return new HorarioModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoHorario = dto.CoHorario,
                CoDia = dto.CoDia,
                HoInicio = dto.HoInicio,
                HoFinal = dto.HoFinal,

                NoDia = dto.NoDia,

            };
        }


    }
}