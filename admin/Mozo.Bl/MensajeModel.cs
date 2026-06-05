using System;
using System.Text.Json.Serialization;
namespace Mozo.Model
{
    [Serializable()]
    public class MensajeModel
    {
        [JsonPropertyName("NoMensajeGenerico")] public string NoMensajeGenerico { get; set; }
        [JsonPropertyName("CoEstado")] public int CoEstado { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }
        [JsonPropertyName("CoTipoMensaje")] public int CoTipoMensaje { get; set; } //EXITO = 1 - INFORMACION = 2 - ADVERTENCIA = 3 - PELIGRO = 4

    }
}
