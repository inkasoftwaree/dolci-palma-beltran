using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class PreguntaModel : BaseModel
    {
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("CoPregunta")] public int? CoPregunta { get; set; }
        [JsonPropertyName("NoPregunta")] public string NoPregunta { get; set; }
        [JsonPropertyName("NoRespuesta")] public string NoRespuesta { get; set; }
    }
}