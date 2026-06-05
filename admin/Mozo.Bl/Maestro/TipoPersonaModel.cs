using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.Model.Maestro
{
    [Serializable()]
    public class TipoPersonaModel : BaseModel
    {
        [JsonPropertyName("FlDesabilitado")] public int? FlDesabilitado { get; set; }

        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [JsonPropertyName("CoTipoPersona")] public int? CoTipoPersona { get; set; }
        
        [JsonPropertyName("NoTipoPersona")] public string NoTipoPersona { get; set; }

        
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }



     

    }
}