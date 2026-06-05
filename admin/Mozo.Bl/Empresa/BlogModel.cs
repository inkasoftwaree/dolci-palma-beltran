using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public class BlogModel : BaseModel
    {
        [JsonPropertyName("CoAutor")] public int? CoAutor { get; set; }
        [JsonPropertyName("FeBlog")] public string FeBlog { get; set; }
        [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }
        [JsonPropertyName("NoSubServicio")] public string NoSubServicio { get; set; }
        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("CoSubServicio")] public int? CoSubServicio { get; set; }

        [JsonPropertyName("CoBlog")] public int? CoBlog { get; set; }
       
        [JsonPropertyName("NoTitulo")] public string NoTitulo { get; set; }
        [JsonPropertyName("TxBlog")] public string TxBlog { get; set; }
        [JsonPropertyName("NoIdeaCentral")] public string NoIdeaCentral { get; set; }
        //[JsonPropertyName("ArchivoCol")] public List<ArchivoModel> ArchivoCol { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }
        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }
        [JsonPropertyName("NoNombreCompleto")] public string NoNombreCompleto { get {
            
                if (NoPersona != null)
                {
                    return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
                }
                else
                {
                    return null;
                }
            
            } }

        

    }
}