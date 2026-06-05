using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public partial class PersonaModel : BaseModel
    {
        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("NoRubro")] public string NoRubro { get; set; }

        [JsonPropertyName("CoProfesion")] public int? CoProfesion { get; set; }
        [JsonPropertyName("NoProfesion")] public string NoProfesion { get; set; }
        [JsonPropertyName("NoCargo")] public string NoCargo { get; set; }
        [JsonPropertyName("CoArea")] public int? CoArea { get; set; }
        [JsonPropertyName("TelCorCol")] public List<TelCorModel> TelCorCol { get; set; }

        //[JsonPropertyName("TipoPersonaCol")] public List<TipoPersonaModel> TipoPersonaCol { get; set; }

        [JsonPropertyName("FeAltaFin")] public string FeAltaFin { get; set; }
        [JsonPropertyName("FeAltaIni")] public string FeAltaIni { get; set; }
        [JsonPropertyName("FeCaduca")] public string FeCaduca { get; set; }

        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }


        [JsonPropertyName("CoCargo")] public int? CoCargo { get; set; }

        [JsonPropertyName("NoCodigoPostal")] public string NoCodigoPostal { get; set; }
        [JsonPropertyName("CoRubro")] public int? CoRubro { get; set; }

        [JsonPropertyName("NoWeb")] public string NoWeb { get; set; }
        [JsonPropertyName("NoUrlFacebook")] public string NoUrlFacebook { get; set; }
        [JsonPropertyName("NoUrlTwitter")] public string NoUrlTwitter { get; set; }
        [JsonPropertyName("NoUrlYoutube")] public string NoUrlYoutube { get; set; }
        [JsonPropertyName("NoUrlLinkedLn")] public string NoUrlLinkedLn { get; set; }







    }


}