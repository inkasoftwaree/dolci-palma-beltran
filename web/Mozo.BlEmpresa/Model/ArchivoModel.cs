using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class ArchivoModel
    {
        [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
        [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }
        [JsonPropertyName("NuTamano")] public int? NuTamano { get; set; }
        [JsonPropertyName("BlArchivo")] public byte[] BlArchivo { get; set; }


        [Description("Nombre del archivo con ubicación completa en el disco")]
        [JsonPropertyName("NoRutaCompleta")] public string NoRutaCompleta { get; set; }


        [Description("Nombre del archivo con la extensión")]
        public string NoArchivoConExtension
        {
            get
            {
                return NoArchivo != null ? string.Concat(NoArchivo, ".", NoExtension) : null;
            }
        }

    }

}