using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Boga;
using Mozo.Model;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class DocumentoMapper
    {
        public static DocumentoEntity Map(DocumentoModel dto)
        {
            return new DocumentoEntity()
            {

                CoExpediente = dto.CoExpediente,
                CoDocumento = dto.CoDocumento,
                CoTipoDocumento = dto.CoTipoDocumento,
                NoTipoDocumento = dto.NoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                NuAnno = dto.NuAnno,
                FeDocumento = dto.FeDocumento.FechaBd(),
                TxAsunto = dto.TxAsunto,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension,


                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },


               

            }.SetValueDefault(dto);
        }

        public static DocumentoModel Map(DocumentoEntity dto)
        {
            return dto == null ? null : new DocumentoModel()
            {              
                CoExpediente = dto.CoExpediente,
                CoDocumento = dto.CoDocumento,
                CoTipoDocumento = dto.CoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                NuAnno = dto.NuAnno,
                FeDocumento = dto.FeDocumento,
                TxAsunto = dto.TxAsunto,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension,
                NoTipoDocumento = dto.NoTipoDocumento,
                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

            }.SetValueDefault(dto);
        }


    }
}