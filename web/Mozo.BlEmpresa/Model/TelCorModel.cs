using System.Text.Json.Serialization;

namespace Mozo.BlEmpresa.Model
{
    public partial class TelCorModel : BaseModel
    {
        [JsonPropertyName("CoTelCor")] public int? CoTelCor { get; set; }
        [JsonPropertyName("CoTipoTelCor")] public int? CoTipoTelCor { get; set; }
        [JsonPropertyName("NoTipoTelCor")] public string NoTipoTelCor { get; set; }
        [JsonPropertyName("CoClasificacion")] public int? CoClasificacion { get; set; }
        [JsonPropertyName("NoTelCor")] public string NoTelCor { get; set; }


    }
}