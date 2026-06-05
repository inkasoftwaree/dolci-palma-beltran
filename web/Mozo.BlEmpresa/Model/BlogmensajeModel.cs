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
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class BlogMensajeModel : BaseModel
    {
        [JsonPropertyName("CoBlog")] public int? CoBlog { get; set; }
        [JsonPropertyName("CoBlogMensaje")] public int? CoBlogMensaje { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }
    }
}