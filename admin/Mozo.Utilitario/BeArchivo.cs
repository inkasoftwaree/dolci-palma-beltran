using System;
using System.Text.Json.Serialization;


[Serializable()]
public class BeArchivo : BeBase
{
    //Inicio : IArchivo
    [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
    [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }
    [JsonPropertyName("NuTamano")] public string NuTamano { get; set; }
    [JsonPropertyName("BlArchivo")] public byte[] BlArchivo { get; set; }
    [JsonPropertyName("NoRutaCompleta")] public string NoRutaCompleta { get; set; }

    [JsonPropertyName("FlPrefijo")] public int FlPrefijo { get; set; }

    public string NoCompletoArchivo
    {
        get
        {
            return NoArchivo != null && NoExtension != null ? string.Concat(NoArchivo, ".", NoExtension) : null;

        }
    }

    [JsonPropertyName("EnviarA")] public int EnviarA { get; set; }
    [JsonPropertyName("CoTipoArchivo")] public int CoTipoArchivo { get; set; }

    //Fin : IArchivo


}