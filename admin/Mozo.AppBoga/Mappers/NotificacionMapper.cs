using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Boga;
using Mozo.Model;
using Mozo.Model.Boga;
namespace Mozo.AppBoga.Mappers
{
    public static class NotificacionMapper
    {
        public static NotificacionEntity Map(NotificacionModel dto)
        {
            return new NotificacionEntity()
            {               
                CoExpediente = dto.CoExpediente,
                CoNotificacion = dto.CoNotificacion,
                CoDocumento = dto.CoDocumento,
                TxDescripcion = dto.TxDescripcion,
                FeNotificacion = dto.FeNotificacion.FechaBd(),
                CoNotificado = dto.CoNotificado,
                NoVinculo = dto.NoVinculo,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension,
                NoNotificado = dto.NoNotificado,

                NoTipoDocumento = dto.NoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                NuAnno = dto.NuAnno,

                NuNotificacion = dto.NuNotificacion,
                NuAnnoDocumento = dto.NuAnnoDocumento,
                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },
            
            }.SetValueDefault(dto);
        }

        public static NotificacionModel Map(NotificacionEntity dto)
        {
            return dto == null ? null : new NotificacionModel()
            {
                CoExpediente = dto.CoExpediente,
                CoNotificacion = dto.CoNotificacion,
                CoDocumento = dto.CoDocumento,
                TxDescripcion = dto.TxDescripcion,
                FeNotificacion = dto.FeNotificacion,
                CoNotificado = dto.CoNotificado,
                NoVinculo = dto.NoVinculo,
                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension,
                NoNotificado = dto.NoNotificado,

                NoTipoDocumento = dto.NoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                NuAnno = dto.NuAnno,

                NuNotificacion = dto.NuNotificacion,
                NuAnnoDocumento = dto.NuAnnoDocumento,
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