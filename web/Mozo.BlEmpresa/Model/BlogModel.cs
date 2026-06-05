using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class BlogModel : BaseModel
    {
        [JsonPropertyName("CoAutor")] public int? CoAutor { get; set; }
        [JsonPropertyName("FeBlog")] public string FeBlog { get; set; }
        [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }
        [JsonPropertyName("NoSubServicio")] public string NoSubServicio { get; set; }
        [JsonPropertyName("CoBlog")] public int? CoBlog { get; set; }
        [JsonPropertyName("CoAreaEstudio")] public int? CoAreaEstudio { get; set; }
        [JsonPropertyName("NoTitulo")] public string NoTitulo { get; set; }
        [JsonPropertyName("TxBlog")] public string TxBlog { get; set; }
        [JsonPropertyName("NoIdeaCentral")] public string NoIdeaCentral { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

        [JsonPropertyName("MensajeModelCol")] public IEnumerable<BlogMensajeModel> BlogMensajeCol { get; set; }


        public int? NuPageSizeCurrent()
        {
            int? result = NuRow % NuPageSize;
            return result == 0 ? (NuRow / NuPageSize) : (NuRow / NuPageSize) + 1;
        }

    }
}