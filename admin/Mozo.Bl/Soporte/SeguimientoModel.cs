using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Soporte
{
    [Serializable()]
    public class SeguimientoModel : BaseModel
    {
        [BasicAttr()] [JsonPropertyName("CoSeguimiento")] public int? CoSeguimiento { get; set; }
        [BasicAttr()] [JsonPropertyName("CoSoporte")] public int? CoSoporte { get; set; }
        [JsonPropertyName("TxSeguimiento")] public string TxSeguimiento { get; set; }
        [JsonPropertyName("NuDuracion")] public int? NuDuracion { get; set; }
        [JsonPropertyName("CoTipoTiempo")] public int? CoTipoTiempo { get; set; }
        [JsonPropertyName("TxSoporte")] public string TxSoporte { get; set; }
        [JsonPropertyName("FeIngreso")] public string FeIngreso { get; set; }
        [JsonPropertyName("HoIngreso")] public string HoIngreso { get; set; }


        [JsonPropertyName("NoDuracion")] public string NoDuracion { get; set; }

        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

      
    }
}