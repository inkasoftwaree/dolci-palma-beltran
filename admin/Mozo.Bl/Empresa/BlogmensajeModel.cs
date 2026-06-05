using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public class BlogMensajeModel : BaseModel
    {
        [JsonPropertyName("CoBlog")] public int? CoBlog { get; set; }
        [JsonPropertyName("CoBlogMensaje")] public int? CoBlogMensaje { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }

        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

    }
}