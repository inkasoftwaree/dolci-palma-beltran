using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Soporte;
using Mozo.Model;
using Mozo.Model.Soporte;

namespace Mozo.AppSoporte.Mappers
{
    public class SoporteMapper
    {

        public static SoporteEntity Map(SoporteModel dto)
        {
            return new SoporteEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoSoporte = dto.CoSoporte,
                FeIngreso = dto.FeIngreso.FechaBd(dto.HoIngreso),
                FeCierre = dto.FeCierre.FechaBd(dto.HoCierre),
                FeLimite = dto.FeLimite.FechaBd(dto.HoLimite),


                NoTipoSoporte = dto.NoTipoSoporte,
                NoUsuarioRegistro = dto.NoUsuarioRegistro,
                NoUsuarioAsignado = dto.NoUsuarioAsignado,
                NoUsuarioAtendido = dto.NoUsuarioAtendido,

             
                NoClasificacion = dto.NoClasificacion,

                NoSubClasificacion = dto.NoSubClasificacion,
                NoDocumento = dto.NoDocumento,



                CoUbicacion = dto.CoUbicacion,


                TxProblema = dto.TxProblema,
                TxSoporte = dto.TxSoporte,
                NoGrupo = dto.NoGrupo,

                CoGrupo = dto.CoGrupo,


                CoClasificacion = dto.CoClasificacion,
                CoSubClasificacion = dto.CoSubClasificacion,


                //CoUsuario = dto.CoUsuario,
                CoUsuarioRegistro = dto.CoUsuarioRegistro,

                CoCliente = dto.CoCliente,
                CoEspecialista = dto.CoEspecialista,


                CoTipoSoporte = dto.CoTipoSoporte,


                NoDuracion = dto.NoDuracion,
                NoEstado = dto.NoEstado,
                NoUbicacion = dto.NoUbicacion,
                NoCcp = dto.NoCcp,
                NoArea = dto.NoArea,
                CoArea = dto.CoArea,

                NoRutaArchivo = dto.NoRutaArchivo,

                NuDuracion = dto.NuDuracion,
                CoTipoTiempo = dto.CoTipoTiempo,

                //CoClasificacionCoSubClasificacion = dto.CoClasificacionCoSubClasificacion,

                FeCorreoEnviado = dto.FeCorreoEnviado.FechaBd(dto.HoCorreoEnviado),



                NoCorreoRegistro = dto.NoCorreoRegistro,
                NoCorreoAsignado = dto.NoCorreoAsignado,
                NoCorreoAtendido = dto.NoCorreoAtendido,


            

                //CoSoporteDetalle = dto.CoSoporteDetalle,
                TxDescripcion = dto.TxDescripcion,
             

           

             
                QtGrupoSoporte = dto.QtGrupoSoporte,
                QtGrupoDesarrollo = dto.QtGrupoDesarrollo,
                QtGrupoEstadistica = dto.QtGrupoEstadistica,

              
                CoGrupoDesarrollo = dto.CoGrupoDesarrollo,
                CoGrupoSoporte = dto.CoGrupoSoporte,
                CoGrupoEstadistica = dto.CoGrupoEstadistica,


                QtDia = dto.QtDia,
                QtSoporte = dto.QtSoporte,

                FeIngresoIni= dto.FeIngresoIni.FechaBd(),
                FeIngresoFin = dto.FeIngresoFin.FechaBd(),


                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

            }.SetValueDefault(dto); ;
        }



        public static SoporteModel Map(SoporteEntity dto)
        {


            return dto == null ? null : new SoporteModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoSoporte = dto.CoSoporte,
                FeIngreso = dto.FeIngreso,
                FeCierre = dto.FeCierre,
                FeLimite = dto.FeLimite,
                //HoIngreso = dto.HoIngreso,
                //HoCierre = dto.HoCierre,
                //HoLimite = dto.HoLimite,


                NoTipoSoporte = dto.NoTipoSoporte,
                NoUsuarioRegistro = dto.NoUsuarioRegistro,
                NoUsuarioAsignado = dto.NoUsuarioAsignado,
                NoUsuarioAtendido = dto.NoUsuarioAtendido,


                NoClasificacion = dto.NoClasificacion,

                NoSubClasificacion = dto.NoSubClasificacion,
                NoDocumento = dto.NoDocumento,



                CoUbicacion = dto.CoUbicacion,


                TxProblema = dto.TxProblema,
                TxSoporte = dto.TxSoporte,
                NoGrupo = dto.NoGrupo,

                CoGrupo = dto.CoGrupo,


                CoClasificacion = dto.CoClasificacion,
                CoSubClasificacion = dto.CoSubClasificacion,


                //CoUsuario = dto.CoUsuario,
                CoUsuarioRegistro = dto.CoUsuarioRegistro,

                CoCliente = dto.CoCliente,
                CoEspecialista = dto.CoEspecialista,


                CoTipoSoporte = dto.CoTipoSoporte,


                NoDuracion = dto.NoDuracion,
                NoEstado = dto.NoEstado,
                NoUbicacion = dto.NoUbicacion,
                NoCcp = dto.NoCcp,
                NoArea = dto.NoArea,
                CoArea = dto.CoArea,


                NoRutaArchivo = dto.NoRutaArchivo,

                NuDuracion = dto.NuDuracion,
                CoTipoTiempo = dto.CoTipoTiempo,

                //CoClasificacionCoSubClasificacion = dto.CoClasificacionCoSubClasificacion,

                FeCorreoEnviado = dto.FeCorreoEnviado,



                NoCorreoRegistro = dto.NoCorreoRegistro,
                NoCorreoAsignado = dto.NoCorreoAsignado,
                NoCorreoAtendido = dto.NoCorreoAtendido,




                //CoSoporteDetalle = dto.CoSoporteDetalle,
                TxDescripcion = dto.TxDescripcion,





                QtGrupoSoporte = dto.QtGrupoSoporte,
                QtGrupoDesarrollo = dto.QtGrupoDesarrollo,
                QtGrupoEstadistica = dto.QtGrupoEstadistica,


                CoGrupoDesarrollo = dto.CoGrupoDesarrollo,
                CoGrupoSoporte = dto.CoGrupoSoporte,
                CoGrupoEstadistica = dto.CoGrupoEstadistica,


                QtDia = dto.QtDia,
                QtSoporte = dto.QtSoporte,

                FeIngresoIni = dto.FeIngresoIni.FechaBd(),
                FeIngresoFin = dto.FeIngresoFin.FechaBd(),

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