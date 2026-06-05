using System;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class PerfilPrivilegioModel : BaseModel
    {
        [JsonPropertyName("CoMenu")] public int? CoMenu { get; set; }
        [JsonPropertyName("CoPaginaPadre")] public int? CoPaginaPadre { get; set; }
        [JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }
        [JsonPropertyName("CoPagina")] public int? CoPagina { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        
    }
}