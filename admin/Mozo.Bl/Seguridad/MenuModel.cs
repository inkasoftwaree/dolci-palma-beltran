using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class MenuModel : BaseModel
    {
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("CoMenu")] public int? CoMenu { get; set; }
        [JsonPropertyName("NoMenu")] public string NoMenu { get; set; }
        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        
        [JsonPropertyName("PaginalCol")] public List<PaginaModel> PaginalCol { get; set; }

        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
     

        //[JsonPropertyName("PaginaFlotanteCol")] public List<PaginaFlotanteModel> PaginaFlotanteCol { get; set; }

        //[JsonPropertyName("ServicioWebCol")] public List<ServicioWebModel> ServicioWebCol { get; set; }

    }
}