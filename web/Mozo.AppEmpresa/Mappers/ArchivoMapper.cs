using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;

namespace Mozo.AppEmpresa.Mappers
{
    public static class ArchivoMapper
    {

        public static ArchivoEntity Map(ArchivoModel dto)
        {
            return new ArchivoEntity()
            {
                BlArchivo = dto.BlArchivo,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension

            };
        }



        public static ArchivoModel Map(ArchivoEntity dto)
        {


            return dto == null ? null : new ArchivoModel()
            {

                BlArchivo = dto.BlArchivo,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension
            };
        }

    }
}
