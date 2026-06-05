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
    public class MovimientoEstadoModel : BaseModel
    {        
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoMovimientoEstado")] public int? CoMovimientoEstado { get; set; }
        [JsonPropertyName("CoEstadoAnterior")] public int? CoEstadoAnterior { get; set; }
        [JsonPropertyName("CoEstadoActual")] public int? CoEstadoActual { get; set; }
        [JsonPropertyName("FeMovimientoEstado")] public string FeMovimientoEstado { get; set; }
        [JsonPropertyName("NoEstadoAnterior")] public string NoEstadoAnterior { get; set; }

        [JsonPropertyName("NoEstadoActual")] public string NoEstadoActual { get; set; }




    }
}