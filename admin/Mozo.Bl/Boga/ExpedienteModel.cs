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
    public class ExpedienteModel : BaseModel
    {
        [JsonPropertyName("CoTabExpediente")] public int? CoTabExpediente { get; set; }
        [JsonPropertyName("NoResponsable")] public string NoResponsable { get; set; }
        [JsonPropertyName("NoMateria")] public string NoMateria { get; set; }
        [JsonPropertyName("NoSubMateria")] public string NoSubMateria { get; set; }
        [JsonPropertyName("NoEstado")] public string NoEstado { get; set; }
       
        [JsonPropertyName("CoExpediente")] public int? CoExpediente { get; set; }
        [JsonPropertyName("CoMateria")] public int? CoMateria { get; set; }
        [JsonPropertyName("CoSubMateria")] public int? CoSubMateria { get; set; }
        [JsonPropertyName("NuExpediente")] public int? NuExpediente { get; set; }
        [JsonPropertyName("NuAnno")] public int? NuAnno { get; set; }
        [JsonPropertyName("FeExpediente")] public string FeExpediente { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("CoEstado")] public int? CoEstado { get; set; }


        [JsonPropertyName("CoArea")] public int? CoArea { get; set; }
        [JsonPropertyName("CoResponsable")] public int? CoResponsable { get; set; }
        [JsonPropertyName("FlVisualiza")] public int? FlVisualiza { get; set; }

        [JsonPropertyName("NoArea")] public string NoArea { get; set; }
        [JsonPropertyName("NoAreaSigla")] public string NoAreaSigla { get; set; }
      

    }
}