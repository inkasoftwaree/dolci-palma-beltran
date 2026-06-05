using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class PerfilModel : BaseModel
    {

        [JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }
        [JsonPropertyName("NoPerfil")] public string NoPerfil { get; set; }
        [JsonPropertyName("PerfilPrivilegioCol")] public IEnumerable<PerfilPrivilegioModel> PerfilPrivilegioCol { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }

      
    }
}