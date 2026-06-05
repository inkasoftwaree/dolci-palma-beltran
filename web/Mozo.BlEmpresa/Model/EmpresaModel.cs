using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
///<summary>
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class EmpresaModel : BaseModel
    {
        [JsonPropertyName("HorarioCol")] public List<HorarioModel> HorarioCol { get; set; }
        [JsonPropertyName("NoEmail")] public string NoEmail { get; set; }
        [JsonPropertyName("NoMensaje")] public string NoMensaje { get; set; }


        
            [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }
        [JsonPropertyName("NoVision")] public string NoVision { get; set; }
        [JsonPropertyName("NoMision")] public string NoMision { get; set; }
        [JsonPropertyName("TxQuienSoy")] public string TxQuienSoy { get; set; }
        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoCelular")] public string NoCelular { get; set; }
        [JsonPropertyName("NoUrl")] public string NoUrl { get; set; }
        [JsonPropertyName("NoUrlFacebook")] public string NoUrlFacebook { get; set; }
        [JsonPropertyName("NoUrlTwitter")] public string NoUrlTwitter { get; set; }
        [JsonPropertyName("NoUrlYoutube")] public string NoUrlYoutube { get; set; }
        [JsonPropertyName("NoUrlLinkedLn")] public string NoUrlLinkedLn { get; set; }


        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

        // [JsonPropertyName("FlModuloUsuario")] public int? FlModuloUsuario { get; set; }




    }
}