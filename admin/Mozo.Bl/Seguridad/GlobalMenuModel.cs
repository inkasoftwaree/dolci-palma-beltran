using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class GlobalMenuModel
    {
        [JsonPropertyName("PaginaSeleccionada")] public PaginaModel PaginaSeleccionada { get; set; }
        [JsonPropertyName("SubPaginaSeleccionada")] public SubPaginaModel SubPaginaSeleccionada { get; set; }
        [JsonPropertyName("ModuloUsuarioCol")] public List<ModuloUsuarioModel> ModuloUsuarioCol { get; set; }


    }

    [Serializable()]
    public class GlobalTokenModel
    {
        
        //[JsonPropertyName("CoUsuarioLogin")] public int? CoUsuarioLogin { get; set; }
        //[JsonPropertyName("NoScheme")] public string NoScheme { get; set; }
        [JsonPropertyName("NoAccessToken")] public string NoAccessToken { get; set; }

        [JsonPropertyName("NoRefreshToken")] public string NoRefreshToken { get; set; }

        //[JsonPropertyName("NuDuration")] public int NuDuration { get; set; }
        [JsonPropertyName("FeUtcExpiration")] public long? FeUtcExpiration { get; set; }
        [JsonPropertyName("FeUtcIssued")] public long? FeUtcIssued { get; set; }
        

        //[JsonPropertyName("NuDuration")] public double? NuDuration { get; set; }
        //[JsonPropertyName("CoUsuarioLogin")] public int? CoUsuarioLogin { get; set; }


    }
}
