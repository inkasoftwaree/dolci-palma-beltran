using System.Collections.Generic;
namespace Mozo.Entity.Soporte
{

    public class SoporteEntity : BaseEntity
    {
        public string TxDescripcion { get; set; }
        public int? NuDuracion { get; set; }
        public int? CoCliente { get; set; }
        public int? CoTipoTiempo { get; set; }
        public string FeCierre { get; set; }
        public string FeLimite { get; set; }
        public string NoEmail { get; set; }
        public string NoDocumento { get; set; }



        public string FeCorreoEnviado { get; set; }
        public int? CoUbicacion { get; set; }
       

        public string FeIngreso { get; set; }
        public string HoIngreso { get; set; }
        public int? CoSubClasificacion { get; set; }
        public int? CoArea { get; set; }
        public int? CoGrupo { get; set; }
        public int? CoSoporte { get; set; }
        public string TxProblema { get; set; }

        public string TxDetalle { get; set; }


        public string NoRutaArchivo { get; set; }

        public string FeIngresoIni { get; set; }


        public ArchivoEntity Archivo { get; set; }
        public string FeIngresoFin { get; set; }
        public string TxSoporte { get; set; }
        public int? CoEspecialista { get; set; }

        public int? CoUsuarioRegistro { get; set; }

        public int? CoClasificacion { get; set; }
        public int? CoTipoSoporte { get; set; }


        public int? QtDia { get; set; }


        public int? QtGrupoSoporte { get; set; }
        public int? QtGrupoDesarrollo { get; set; }
        public int? QtGrupoEstadistica { get; set; }

        public int? CoGrupoDesarrollo { get; set; }
        public int? CoGrupoSoporte { get; set; }
        public int? CoGrupoEstadistica { get; set; }


        public string NoArea { get; set; }

        //public int? CoSoporteDetalle { get; set; }
        public string NoTipoSoporte { get; set; }

        public string NoClasificacion { get; set; }

        public string NoSubClasificacion { get; set; }

        public string NoSoporteDetalle { get; set; }


        public string NoEstado { get; set; }

        public string NoUbicacion { get; set; }

        public string NoCcp { get; set; }


        public int? QtSoporte { get; set; }



        public string CoClasificacionCoSubClasificacion { get; set; }





        public string HoCorreoEnviado { get; set; }


        public string HoLimite { get; set; }
        public string HoCierre { get; set; }

        public string NoGrupo { get; set; }


        public string NoUsuarioRegistro { get; set; }
        public string NoUsuarioAsignado { get; set; }
        public string NoUsuarioAtendido { get; set; }

        public string NoCorreoRegistro { get; set; }
        public string NoCorreoAsignado { get; set; }
        public string NoCorreoAtendido { get; set; }

        public string NoDuracion { get; set; }

        public List<SeguimientoEntity> SeguimientoCol { get; set; }


    }



    public class EstadisticaEntity : BaseEntity
    {


        public List<SoporteEntity> AreaCol { get; set; }


        public List<SoporteEntity> ClasificacionCol { get; set; }

        public List<SoporteEntity> DiaCol { get; set; }

        public List<SoporteEntity> DuracionCol { get; set; }
        public List<SoporteEntity> EstadoCol { get; set; }

        public List<SoporteEntity> ProblemaCol { get; set; }

        public List<SoporteEntity> TipoSoporteCol { get; set; }


        public string NoEstado { get; set; }
        public string NoTipoSoporte { get; set; }
        public string NoClasificacion { get; set; }
        public string TxDescripcion { get; set; }
        public string TxProblema { get; set; }
        public string NoSubClasificacion { get; set; }

        public string NoGrupo { get; set; }
        public string FeIngreso { get; set; }

        public int? CoClasificacion { get; set; }
        public int? CoSoporteDetalle { get; set; }
        public int? CoSubClasificacion { get; set; }
        public int? QtGrupoSoporte { get; set; }
        public int? QtGrupoDesarrollo { get; set; }
        public int? QtGrupoEstadistica { get; set; }
        public int? CoGrupo { get; set; }
        public int? CoGrupoDesarrollo { get; set; }
        public int? CoGrupoSoporte { get; set; }

        public int? CoGrupoEstadistica { get; set; }
        public int? QtDia { get; set; }
        public int? QtSoporte { get; set; }








    }
}