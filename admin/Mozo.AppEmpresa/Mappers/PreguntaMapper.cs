using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class PreguntaMapper
    {
        public static PreguntaEntity Map(PreguntaModel dto)
        {
            return new PreguntaEntity()
            {               
                CoPregunta = dto.CoPregunta,
                NoPregunta = dto.NoPregunta,
                NuOrden = dto.NuOrden,
                NoRespuesta = dto.NoRespuesta,
            }.SetValueDefault(dto);
        }

        public static PreguntaModel Map(PreguntaEntity dto)
        {
            return dto == null ? null : new PreguntaModel()
            {               
                CoPregunta = dto.CoPregunta,
                NoPregunta = dto.NoPregunta,
                NuOrden = dto.NuOrden,
                NoRespuesta = dto.NoRespuesta,

            }.SetValueDefault(dto);
        }


    }
}