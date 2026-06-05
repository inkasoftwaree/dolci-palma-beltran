using System;
using System.Text.Json.Serialization;


namespace Mozo.Model.Maestro
{
    [Serializable()]
    public partial class ParametroModel : BaseModel
    {
        //int? 
        [JsonPropertyName("CoParametro")] public int? CoParametro { get; set; }
        [JsonPropertyName("NoCampo")] public string NoCampo { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NoValor")] public string NoValor { get; set; }
        [JsonPropertyName("NoNombre")] public string NoNombre { get; set; }
        [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }

    }
}