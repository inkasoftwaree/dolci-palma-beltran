using System;
using System.Collections.Generic;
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
    public class DocumentoModel : BaseModel
    {
        // [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }
        [JsonPropertyName("NuDocumento")] public int? NuDocumento { get; set; }
        [JsonPropertyName("NuAnno")] public int? NuAnno { get; set; }
        
        [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoDocumento")] public int? CoDocumento { get; set; }
        //[JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
        [JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }
        [JsonPropertyName("TxAsunto")] public string TxAsunto { get; set; }

        [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
        [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }

        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

        [JsonPropertyName("NotificacionCol")] public List<NotificacionModel> NotificacionCol { get; set; }



    }
}