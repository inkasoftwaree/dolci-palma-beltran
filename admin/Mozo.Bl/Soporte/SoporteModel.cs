using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Soporte
{
    [Serializable()]
    public class SoporteModel : BaseModel
    {
        [BasicAttr()] [JsonPropertyName("CoSoporte")] public int? CoSoporte { get; set; }
        [BasicAttr()] [JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
        [JsonPropertyName("TxProblema")] public string TxProblema { get; set; }
        //[JsonPropertyName("CoUsuarioAtendido")] public int? CoUsuarioAtendido { get; set; }
        [JsonPropertyName("TxDetalle")] public string TxDetalle { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("NoArea")] public string NoArea { get; set; }        
        [JsonPropertyName("NoRutaArchivo")] public string NoRutaArchivo { get; set; }
        [JsonPropertyName("FeIngresoIni")] public string FeIngresoIni { get; set; }
        [JsonPropertyName("FeIngresoFin")] public string FeIngresoFin { get; set; }

        [JsonPropertyName("FeStarToEnd")] public string FeStarToEnd { get; set; }


        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }       
        [JsonPropertyName("TxSoporte")] public string TxSoporte { get; set; }
        [JsonPropertyName("CoEspecialista")] public int? CoEspecialista { get; set; }
        [JsonPropertyName("CoUsuarioRegistro")] public int? CoUsuarioRegistro { get; set; }
        [JsonPropertyName("CoClasificacion")] public int? CoClasificacion { get; set; }
        [JsonPropertyName("CoTipoSoporte")] public int? CoTipoSoporte { get; set; }
        [JsonPropertyName("QtDia")] public int? QtDia { get; set; }
        [JsonPropertyName("QtGrupoSoporte")] public int? QtGrupoSoporte { get; set; }
        [JsonPropertyName("QtGrupoDesarrollo")] public int? QtGrupoDesarrollo { get; set; }
        [JsonPropertyName("QtGrupoEstadistica")] public int? QtGrupoEstadistica { get; set; }
        [JsonPropertyName("CoGrupoDesarrollo")] public int? CoGrupoDesarrollo { get; set; }
        [JsonPropertyName("CoGrupoSoporte")] public int? CoGrupoSoporte { get; set; }
        [JsonPropertyName("CoGrupoEstadistica")] public int? CoGrupoEstadistica { get; set; }




        //[JsonPropertyName("CoSoporteDetalle")] public int? CoSoporteDetalle { get; set; }
        [JsonPropertyName("NoTipoSoporte")] public string NoTipoSoporte { get; set; }

        [JsonPropertyName("NoClasificacion")] public string NoClasificacion { get; set; }

        [JsonPropertyName("NoSubClasificacion")] public string NoSubClasificacion { get; set; }

        [JsonPropertyName("NoSoporteDetalle")] public string NoSoporteDetalle { get; set; }


        [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }

        [JsonPropertyName("NoUbicacion")] public string NoUbicacion { get; set; }

        [JsonPropertyName("NoCcp")] public string NoCcp { get; set; }
        [JsonPropertyName("NuDuracion")] public int? NuDuracion { get; set; }
        [JsonPropertyName("CoArea")] public int? CoArea { get; set; }

        [JsonPropertyName("CoSubClasificacion")] public int? CoSubClasificacion { get; set; }
        [JsonPropertyName("CoUbicacion")] public int? CoUbicacion { get; set; }
        [BasicAttr()] [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
        [JsonPropertyName("QtSoporte")] public int? QtSoporte { get; set; }

        [JsonPropertyName("CoTipoTiempo")] public int? CoTipoTiempo { get; set; }
        [JsonPropertyName("FeCierre")] public string FeCierre { get; set; }
        [JsonPropertyName("NoDocumento")] public string NoDocumento { get; set; }



        [JsonPropertyName("FeIngreso")] public string FeIngreso { get; set; }
        [JsonPropertyName("FeCorreoEnviado")] public string FeCorreoEnviado { get; set; }

        [JsonPropertyName("HoCorreoEnviado")] public string HoCorreoEnviado { get; set; }
        [JsonPropertyName("FeLimite")] public string FeLimite { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }

        [JsonPropertyName("HoIngreso")] public string HoIngreso { get; set; }
        [JsonPropertyName("HoLimite")] public string HoLimite { get; set; }
        [JsonPropertyName("HoCierre")] public string HoCierre { get; set; }

        [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }


        [JsonPropertyName("NoUsuarioRegistro")] public string NoUsuarioRegistro { get; set; }
        [JsonPropertyName("NoUsuarioAsignado")] public string NoUsuarioAsignado { get; set; }
        [JsonPropertyName("NoUsuarioAtendido")] public string NoUsuarioAtendido { get; set; }

        [JsonPropertyName("NoCorreoRegistro")] public string NoCorreoRegistro { get; set; }
        [JsonPropertyName("NoCorreoAsignado")] public string NoCorreoAsignado { get; set; }
        [JsonPropertyName("NoCorreoAtendido")] public string NoCorreoAtendido { get; set; }

        [JsonPropertyName("NoDuracion")] public string NoDuracion { get; set; }

        [JsonPropertyName("SeguimientoCol")] public List<SeguimientoModel> SeguimientoCol { get; set; }

      
    }


    [Serializable()]
    public class EstadisticaModel : BaseModel
    {

        [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }
        [JsonPropertyName("NoTipoSoporte")] public string NoTipoSoporte { get; set; }
        [JsonPropertyName("NoClasificacion")] public string NoClasificacion { get; set; }
        //[JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("TxProblema")] public string TxProblema { get; set; }
        [JsonPropertyName("NoSubClasificacion")] public string NoSubClasificacion { get; set; }
     
        [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
        [JsonPropertyName("FeIngreso")] public string FeIngreso { get; set; }

        [JsonPropertyName("CoClasificacion")] public int? CoClasificacion { get; set; }
        [JsonPropertyName("CoSoporteDetalle")] public int? CoSoporteDetalle { get; set; }
        [JsonPropertyName("CoSubClasificacion")] public int? CoSubClasificacion { get; set; }
        [JsonPropertyName("QtGrupoSoporte")] public int? QtGrupoSoporte { get; set; }
        [JsonPropertyName("QtGrupoDesarrollo")] public int? QtGrupoDesarrollo { get; set; }
        [JsonPropertyName("QtGrupoEstadistica")] public int? QtGrupoEstadistica { get; set; }
        [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
        [JsonPropertyName("CoGrupoDesarrollo")] public int? CoGrupoDesarrollo { get; set; }
        [JsonPropertyName("CoGrupoSoporte")] public int? CoGrupoSoporte { get; set; }

        [JsonPropertyName("CoGrupoEstadistica")] public int? CoGrupoEstadistica { get; set; }
        [JsonPropertyName("QtDia")] public int? QtDia { get; set; }
        [JsonPropertyName("QtSoporte")] public int? QtSoporte { get; set; }
        [JsonPropertyName("AreaCol")] public List<SoporteModel> AreaCol { get; set; }


        [JsonPropertyName("ClasificacionCol")] public List<SoporteModel> ClasificacionCol { get; set; }

        [JsonPropertyName("DiaCol")] public List<SoporteModel> DiaCol { get; set; }

        [JsonPropertyName("DuracionCol")] public List<SoporteModel> DuracionCol { get; set; }
        [JsonPropertyName("EstadoCol")] public List<SoporteModel> EstadoCol { get; set; }

        [JsonPropertyName("ProblemaCol")] public List<SoporteModel> ProblemaCol { get; set; }

        [JsonPropertyName("TipoSoporteCol")] public List<SoporteModel> TipoSoporteCol { get; set; }



    }
}