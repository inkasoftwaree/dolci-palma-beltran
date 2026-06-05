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
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public class BandejaEntradaModel : BaseModel
    {
        [JsonPropertyName("NoEtiqueta")] public string NoEtiqueta { get; set; }

        [JsonPropertyName("FlFavorito")] public int? FlFavorito { get; set; }
        [JsonPropertyName("CoEtiqueta")] public int? CoEtiqueta { get; set; }
        [JsonPropertyName("CoBandejaEntrada")] public int? CoBandejaEntrada { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }
        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoAsunto")] public string NoAsunto { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }

        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("NoServicioPadre")] public string NoServicioPadre { get; set; }

        [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }

        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }


    }
}