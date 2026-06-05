using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class ServicioEmpresaModel : BaseModel
    {
        [JsonPropertyName("CoServicioEmpresa")] public int? CoServicioEmpresa { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }

        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("CoServicioPadre")] public int? CoServicioPadre { get; set; }
        [JsonPropertyName("FlMuestraImagen")] public int? FlMuestraImagen { get; set; }
        [JsonPropertyName("NoServicioPadre")] public string NoServicioPadre { get; set; }
        [JsonPropertyName("NoServicio")] public string NoServicio { get; set; }
        [JsonPropertyName("TxDescripcionServicio")] public string TxDescripcionServicio { get; set; }
        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }





    }



    public class ServicioEmpresaPadreModel : BaseModel
    {
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

        [JsonPropertyName("CoServicioPadre")] public int? CoServicioPadre { get; set; }

        [JsonPropertyName("NoServicioPadre")] public string NoServicioPadre { get; set; }

        [JsonPropertyName("ServicioEmpresaCol")] public IEnumerable<ServicioEmpresaModel> ServicioEmpresaCol { get; set; }

    }
}