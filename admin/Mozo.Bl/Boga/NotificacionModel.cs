using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Boga
{
    [Serializable()]
    public class NotificacionModel : BaseModel
    {     
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoNotificacion")] public int? CoNotificacion { get; set; }
        [JsonPropertyName("CoDocumento")] public int? CoDocumento { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("BlNotificacion")] public string BlNotificacion { get; set; }
        [JsonPropertyName("FeNotificacion")] public string FeNotificacion { get; set; }
        [JsonPropertyName("CoNotificado")] public int? CoNotificado { get; set; }
        [JsonPropertyName("NoVinculo")] public string NoVinculo { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

        [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
        [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }
        [JsonPropertyName("NoNotificado")] public string NoNotificado { get; set; }

        [JsonPropertyName("NuDocumento")] public int? NuDocumento { get; set; }
        [JsonPropertyName("NuAnnoDocumento")] public int? NuAnnoDocumento { get; set; }

        [JsonPropertyName("NuNotificacion")] public int? NuNotificacion { get; set; }
        [JsonPropertyName("NuAnno")] public int? NuAnno { get; set; }


    }
}