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
    public static class PreguntaMapper
    {
        public static PreguntaEntity Map(PreguntaModel dto)
        {
            return new PreguntaEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoPregunta = dto.CoPregunta,
                NoPregunta = dto.NoPregunta,
                NuOrden = dto.NuOrden,
                NoRespuesta = dto.NoRespuesta,

            };
        }

        public static PreguntaModel Map(PreguntaEntity dto)
        {
            return new PreguntaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoPregunta = dto.CoPregunta,
                NoPregunta = dto.NoPregunta,
                NuOrden = dto.NuOrden,
                NoRespuesta = dto.NoRespuesta,

            };
        }


    }
}