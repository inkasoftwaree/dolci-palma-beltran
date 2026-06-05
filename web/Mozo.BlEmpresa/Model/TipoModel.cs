using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public partial class TipoModel : BaseModel
    {
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
        [JsonPropertyName("CoSubTipo")] public int? CoSubTipo { get; set; }
        [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
        [JsonPropertyName("NoSubTipo")] public string NoSubTipo { get; set; }
        [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
        [JsonPropertyName("CoSubCoGrupo")] public int? CoSubCoGrupo { get; set; }
        [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }
        [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }

        [JsonPropertyName("NoIcono")] public string NoIcono { get; set; }




    }


    [Serializable()]
    public partial class TipoPadreModel : BaseModel
    {

        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
        [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }

        [JsonPropertyName("TipoCol")] public IEnumerable<TipoModel> TipoCol { get; set; }

    }


}