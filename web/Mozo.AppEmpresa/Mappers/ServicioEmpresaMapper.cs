using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Mappers
{
    public static class ServicioEmpresaMapper
    {
        public static ServicioEmpresaEntity Map(ServicioEmpresaModel dto)
        {
            return new ServicioEmpresaEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoServicioEmpresa = dto.CoServicioEmpresa,
                NuOrden = dto.NuOrden,
                NuSubOrden = dto.NuSubOrden,
                CoServicio = dto.CoServicio,
                CoServicioPadre = dto.CoServicioPadre,
                NoServicioPadre = dto.NoServicioPadre,
                NoServicio = dto.NoServicio,
                FlMuestraImagen = dto.FlMuestraImagen,
                CoEstReg = dto.CoEstReg,
                TxDescripcionServicio = dto.TxDescripcionServicio,

                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }

            };
        }

        public static ServicioEmpresaModel Map(ServicioEmpresaEntity dto)
        {
            return new ServicioEmpresaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoServicioEmpresa = dto.CoServicioEmpresa,
                NuOrden = dto.NuOrden,
                NuSubOrden = dto.NuSubOrden,
                CoServicio = dto.CoServicio,
                CoServicioPadre = dto.CoServicioPadre,
                NoServicioPadre = dto.NoServicioPadre,
                NoServicio = dto.NoServicio,
                FlMuestraImagen = dto.FlMuestraImagen,
                CoEstReg = dto.CoEstReg,
                TxDescripcionServicio = dto.TxDescripcionServicio,

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }

            };
        }


    }
}