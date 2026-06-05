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
    public class BandejaEntradaModel : BaseModel
    {
        [JsonPropertyName("NoEtiqueta")] public string NoEtiqueta { get; set; }
        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("FlFavorito")] public int? FlFavorito { get; set; }
        [JsonPropertyName("CoEtiqueta")] public int? CoEtiqueta { get; set; }
        [JsonPropertyName("CoBandejaEntrada")] public int? CoBandejaEntrada { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }
        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoAsunto")] public string NoAsunto { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }
    }
}