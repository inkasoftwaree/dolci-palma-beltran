using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Maestro
{
    [Serializable()]
    public partial class PersonaModel : BaseModel
    {
        

        [JsonPropertyName("IdContainer")] public string IdContainer { get; set; }
        [JsonPropertyName("IdCombo")] public string IdCombo { get; set; }
        

        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }
        [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
        
        [JsonPropertyName("NoArea")] public string NoArea { get; set; }
        
        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoCelular")] public string NoCelular { get; set; }
        [JsonPropertyName("TxTitulo")] public string TxTitulo { get; set; }

        [JsonPropertyName("FeAlta")] public string FeAlta { get; set; }
        [JsonPropertyName("NoAreaSigla")] public string NoAreaSigla { get; set; }
        [JsonPropertyName("CoEstadoCivil")] public int? CoEstadoCivil { get; set; }

        
        
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
        [JsonPropertyName("NoRubro")] public string NoRubro { get; set; }

        [BasicAttr()] [JsonPropertyName("CoTipoPersona")] public int? CoTipoPersona { get; set; }
        [JsonPropertyName("CoProfesion")] public int? CoProfesion { get; set; }
        [JsonPropertyName("NoProfesion")] public string NoProfesion { get; set; }
        [JsonPropertyName("NoCargo")] public string NoCargo { get; set; }
        [JsonPropertyName("CoArea")] public int? CoArea { get; set; }
        [JsonPropertyName("CoSexo")] public int? CoSexo { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("CoTabPermiso")] public int? CoTabPermiso { get; set; }

        
        [JsonPropertyName("TelCorCol")] public List<TelCorModel> TelCorCol { get; set; }
        [JsonPropertyName("CoPersonaPadre")] public int? CoPersonaPadre { get; set; }
        
        [JsonPropertyName("TipoPersonaCol")] public List<TipoPersonaModel> TipoPersonaCol { get; set; }

        [JsonPropertyName("FeAltaFin")] public string FeAltaFin { get; set; }
        [JsonPropertyName("FeAltaIni")] public string FeAltaIni { get; set; }
        [JsonPropertyName("FeCaduca")] public string FeCaduca { get; set; }

        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }





        [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
        [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
        [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
     
        [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
        [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
        [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }





        [JsonPropertyName("CoCargo")] public int? CoCargo { get; set; }

        [JsonPropertyName("NoCodigoPostal")] public string NoCodigoPostal { get; set; }
        [JsonPropertyName("CoRubro")] public int? CoRubro { get; set; }

        [JsonPropertyName("NoWeb")] public string NoWeb { get; set; }
        [JsonPropertyName("NoUrlFacebook")] public string NoUrlFacebook { get; set; }
        [JsonPropertyName("NoUrlTwitter")] public string NoUrlTwitter { get; set; }
        [JsonPropertyName("NoUrlYoutube")] public string NoUrlYoutube { get; set; }
        [JsonPropertyName("NoUrlLinkedLn")] public string NoUrlLinkedLn { get; set; }



        [BasicAttr()] [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }
        [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }
        [JsonPropertyName("NoNombreCompleto")] public string NoNombreCompleto { get { 
            
                if (NoPersona != null)
                {
                    return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
                }
                else
                {
                    return null;
                }
            
            } }

        [JsonPropertyName("FeNacimiento")] public string FeNacimiento { get; set; }
        

    }


}