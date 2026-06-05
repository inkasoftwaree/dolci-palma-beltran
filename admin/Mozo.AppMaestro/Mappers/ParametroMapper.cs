using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class ParametroMapper
    {

        public static ParametroEntity Map(ParametroModel dto)
        {
            return new ParametroEntity()
            {               
                CoParametro = dto.CoParametro,
                NoCampo = dto.NoCampo,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                NoNombre = dto.NoNombre,
                NoSigla = dto.NoSigla,
             
            }.SetValueDefault(dto);
        }

        public static ParametroModel Map(ParametroEntity dto)
        {
            return dto == null ? null : new ParametroModel()
            {                
                CoParametro = dto.CoParametro,
                NoCampo = dto.NoCampo,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                NoNombre = dto.NoNombre,
                NoSigla = dto.NoSigla,

            }.SetValueDefault(dto);
        }

    }
}
