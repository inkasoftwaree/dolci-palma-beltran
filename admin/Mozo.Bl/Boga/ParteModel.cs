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
    public class ParteModel : BaseModel
    {
      
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoParte")] public int? CoParte { get; set; }
        [JsonPropertyName("CoTipoParte")] public int? CoTipoParte { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }

        [JsonPropertyName("NoTipoParte")] public string NoTipoParte { get; set; }

        [JsonPropertyName("NoParte")] public string NoParte { get; set; }


    }
}