using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Boga
{
    [Serializable()]
    public class MovimientoModel : BaseModel
    {
      
        [JsonPropertyName("CoMovimiento")] public int? CoMovimiento { get; set; }
        [JsonPropertyName("CoCuenta")] public int? CoCuenta { get; set; }
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoCategoria")] public int? CoCategoria { get; set; }
        [JsonPropertyName("CoSubCategoria")] public int? CoSubCategoria { get; set; }
        [JsonPropertyName("CoAreaAnterior")] public int? CoAreaAnterior { get; set; }
        [JsonPropertyName("CoResponsableAnterior")] public int? CoResponsableAnterior { get; set; }
        [JsonPropertyName("CoProveedor")] public int? CoProveedor { get; set; }
        [JsonPropertyName("CoAreaActual")] public int? CoAreaActual { get; set; }
        [JsonPropertyName("CoTipoMovimiento")] public int? CoTipoMovimiento { get; set; }
        [JsonPropertyName("CoResponsableActual")] public int? CoResponsableActual { get; set; }
        [JsonPropertyName("FeMovimiento")] public string FeMovimiento { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("SsMonto")] public double? SsMonto { get; set; }
        [JsonPropertyName("FlPrestamo")] public int? FlPrestamo { get; set; }
        [JsonPropertyName("FeDevolucion")] public string FeDevolucion { get; set; }
        [JsonPropertyName("FlTraspaso")] public int? FlTraspaso { get; set; }
        [JsonPropertyName("CoBeneficiario")] public int? CoBeneficiario { get; set; }
        [JsonPropertyName("SsMontoDevolucion")] public double? SsMontoDevolucion { get; set; }
    }
}