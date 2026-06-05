using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Soporte;
using Mozo.Model;
using Mozo.Model.Soporte;

namespace Mozo.AppSoporte.Mappers
{
    public class SeguimientoMapper
    {
        public static SeguimientoEntity Map(SeguimientoModel dto)
        {
            return new SeguimientoEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoSeguimiento = dto.CoSeguimiento,
                CoSoporte = dto.CoSoporte,
                FeIngreso = dto.FeIngreso.FechaBd(dto.HoIngreso),
                TxSeguimiento = dto.TxSeguimiento,
                TxSoporte = dto.TxSoporte,
                NoDuracion = dto.NoDuracion,
                NuDuracion = dto.NuDuracion,
                CoTipoTiempo = dto.CoTipoTiempo,

                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

            }.SetValueDefault(dto); ;
        }



        public static SeguimientoModel Map(SeguimientoEntity dto)
        {


            return dto == null ? null : new SeguimientoModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoSeguimiento = dto.CoSeguimiento,
                CoSoporte = dto.CoSoporte,
                FeIngreso = dto.FeIngreso,
                TxSeguimiento = dto.TxSeguimiento,
                TxSoporte = dto.TxSoporte,
                NoDuracion = dto.NoDuracion,
                NuDuracion = dto.NuDuracion,
                CoTipoTiempo = dto.CoTipoTiempo,


                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },
            }.SetValueDefault(dto); ;
        }



     

      

          
    }


}