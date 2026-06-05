using System;
using System.Text.Json.Serialization;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.Maestro
{
    [Serializable()]
    public class LocalModel : BaseModel
    {
        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
        [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
        [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
        [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
        [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
        [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
        [JsonPropertyName("NoLocal")] public string NoLocal { get; set; }

    }

}