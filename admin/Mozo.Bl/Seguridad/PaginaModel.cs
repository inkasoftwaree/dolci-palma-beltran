using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class PaginaModel : BaseModel
    { 
             [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("CoTipoPagina")] public int? CoTipoPagina { get; set; }
        [JsonPropertyName("CoPagina")] public int? CoPagina { get; set; }

        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }

        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

        
        [JsonPropertyName("CoMenu")] public int? CoMenu { get; set; }

        [JsonPropertyName("CoPaginaPadre")] public int? CoPaginaPadre { get; set; }
        [JsonPropertyName("CoArea")] public int? CoArea { get; set; }
        [JsonPropertyName("NoControlador")] public string NoControlador { get; set; }
        [JsonPropertyName("NoAccion")] public string NoAccion { get; set; }
        [JsonPropertyName("NoMenu")] public string NoMenu { get; set; }

        [JsonPropertyName("NoOpcion")] public string NoOpcion { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NoParametro")] public string NoParametro { get; set; }

        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
        [JsonPropertyName("NoArea")] public string NoArea { get; set; }

        [JsonPropertyName("SubPaginaCol")] public List<SubPaginaModel> SubPaginaCol { get; set; }

        [JsonPropertyName("PaginaFlotanteCol")] public List<PaginaFlotanteModel> PaginaFlotanteCol { get; set; }

        [JsonPropertyName("ServicioWebCol")] public List<ServicioWebModel> ServicioWebCol { get; set; }

    }
}