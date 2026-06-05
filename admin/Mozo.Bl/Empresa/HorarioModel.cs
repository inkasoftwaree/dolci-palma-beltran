using System;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public class HorarioModel : BaseModel
    {
        [JsonPropertyName("CoHorario")] public int? CoHorario { get; set; }
        [JsonPropertyName("CoDia")] public int? CoDia { get; set; }
        [JsonPropertyName("CoTabEmpresa")] public int? CoTabEmpresa { get; set; }

        

        [JsonPropertyName("NoDia")] public string NoDia { get; set; }
        [JsonPropertyName("HoInicio")] public string HoInicio { get; set; }
        [JsonPropertyName("HoFinal")] public string HoFinal { get; set; }
    }
}