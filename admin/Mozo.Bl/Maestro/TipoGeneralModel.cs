using System;
using System.Text.Json.Serialization;

namespace Mozo.Model.Maestro
{
    [Serializable()]
    public partial class TipoGeneralModel : BaseModel
    {
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        
        [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
        [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }

        //[JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }

        [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }
        [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

    }

}