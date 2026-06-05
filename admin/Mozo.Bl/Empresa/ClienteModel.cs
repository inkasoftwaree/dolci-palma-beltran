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
    public class ClienteModel : BaseModel
    {
        [JsonPropertyName("NoCargo")] public string NoCargo { get; set; }
        [JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
        [JsonPropertyName("NoCliente")] public string NoCliente { get; set; }
        [JsonPropertyName("TxOpinion")] public string TxOpinion { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }
        [JsonPropertyName("FlOpinion")] public int? FlOpinion { get; set; }
    }
}