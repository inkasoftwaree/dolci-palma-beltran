using System;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class EmpresaModuloModel : BaseModel
    {
        //[JsonPropertyName("CoEmpresa")] public string CoEmpresa { get; set; }

        //[JsonPropertyName("NoModulo")] public string NoModulo { get; set; }

        //[JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }

       

    }
}