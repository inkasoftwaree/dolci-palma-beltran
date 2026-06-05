using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class IngresoModel : BaseModel
    {
        //        CoPermiso int Unchecked
        //CoPersona int Unchecked
        //CoEmpresa int Unchecked
        //FeIngreso char (14)	Unchecked
        //FeSalida    char (14)	Unchecked
        //NoIp    varchar(30) Checked

        [JsonPropertyName("CoIngreso")] public int? CoIngreso { get; set; }
        [JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }
        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [JsonPropertyName("FeUtcIngreso")] public long? FeUtcIngreso { get; set; }      
        [JsonPropertyName("FeUtcSalida")] public long? FeUtcSalida { get; set; }
        [JsonPropertyName("NoIp")] public string NoIp { get; set; }

        [JsonPropertyName("NoRefreshToken")] public string NoRefreshToken { get; set; }



    }
}