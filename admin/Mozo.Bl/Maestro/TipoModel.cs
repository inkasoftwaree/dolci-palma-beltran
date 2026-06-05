using System;
using System.Text.Json.Serialization;

namespace Mozo.Model.Maestro
{
    [Serializable()]
    public partial class TipoModel : BaseModel
    {
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("CoSubTipo")] public int? CoSubTipo { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }
        [JsonPropertyName("NoSubTipo")] public string NoSubTipo { get; set; }
        [JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
        [JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
        [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
        [JsonPropertyName("CoGrupoPadre")] public int? CoGrupoPadre { get; set; }
        [JsonPropertyName("CoTipoPadre")] public int? CoTipoPadre { get; set; }
        [JsonPropertyName("NoGrupoPadre")] public string NoGrupoPadre { get; set; }
        [JsonPropertyName("NoTipoPadre")] public string NoTipoPadre { get; set; }
        [JsonPropertyName("NoSigla")] public string NoSigla { get; set; }
        [JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NoArchivo")] public string NoArchivo { get; set; }
        [JsonPropertyName("NoArchivoFormato")] public string NoArchivoFormato { get; set; }
        [JsonPropertyName("QtHijo")] public int? QtHijo { get; set; }
        [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
        [JsonPropertyName("NoIcono")] public string NoIcono { get; set; }

        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        

        


    }



}