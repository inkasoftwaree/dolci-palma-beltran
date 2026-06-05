using System.Text.Json.Serialization;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model
{
    public class UbigeoModel : BaseModel
    {
        [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
        [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
        [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
        [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
        [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
    }
}