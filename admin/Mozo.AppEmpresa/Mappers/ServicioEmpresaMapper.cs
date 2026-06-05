using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Empresa;
using Mozo.Model;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class ServicioEmpresaMapper
    {
        public static ServicioEmpresaEntity Map(ServicioEmpresaModel dto)
        {
            return new ServicioEmpresaEntity()
            {
                CoServicioEmpresa = dto.CoServicioEmpresa,
                CoServicio = dto.CoServicio,
                NoServicio = dto.NoServicio,
                NoSubServicio = dto.NoSubServicio,
                TxDescripcionServicio = dto.TxDescripcionServicio,
                FlMuestraImagen = dto.FlMuestraImagen,
                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },
            }.SetValueDefault(dto);
        }

        public static ServicioEmpresaModel Map(ServicioEmpresaEntity dto)
        {
            return dto == null ? null : new ServicioEmpresaModel()
            {
                CoServicioEmpresa = dto.CoServicioEmpresa,
                CoServicio = dto.CoServicio,
                NoServicio = dto.NoServicio,
                NoSubServicio = dto.NoSubServicio,
                TxDescripcionServicio = dto.TxDescripcionServicio,
                FlMuestraImagen = dto.FlMuestraImagen,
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