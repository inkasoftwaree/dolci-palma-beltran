using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public partial class ServicioEmpresaModel : BaseModel
    {
        [JsonPropertyName("CoServicioEmpresa")] public int? CoServicioEmpresa { get; set; }
        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }

        [JsonPropertyName("FlMuestraImagen")] public int? FlMuestraImagen { get; set; }
        [JsonPropertyName("CoSubServicio")] public int? CoSubServicio { get; set; }
        [JsonPropertyName("NoSubServicio")] public string NoSubServicio { get; set; }
        [JsonPropertyName("TxDescripcionServicio")] public string TxDescripcionServicio { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }
    }
    public partial class ServicioEmpresaModel : BaseModel
    {

        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }

    }
}