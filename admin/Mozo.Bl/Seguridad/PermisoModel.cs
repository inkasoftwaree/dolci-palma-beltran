using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public partial class PermisoModel : BaseModel
    {
        [JsonPropertyName("CoIngreso")] public int? CoIngreso { get; set; }
        [JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }

        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [JsonPropertyName("CoTabPermiso")] public int? CoTabPermiso { get; set; }


        [JsonPropertyName("FeCaduca")] public string FeCaduca { get; set; }
        [JsonPropertyName("NoClaveNuevo")] public string NoClaveNuevo { get; set; }
        [JsonPropertyName("ModuloUsuarioCol")] public List<ModuloUsuarioModel> ModuloUsuarioCol { get; set; }

        [JsonPropertyName("NoCapcha")] public string NoCapcha { get; set; }
        [JsonPropertyName("NoCapchaSistema")] public string NoCapchaSistema { get; set; }

        [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }


        [JsonPropertyName("FeExpiracion")] public string FeExpiracion { get; set; }
        [JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }

        [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }


        [JsonPropertyName("NoCelular")] public string NoCelular { get; set; }

        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoCorreoClave")] public string NoCorreoClave { get; set; }


        [JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }

        [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }
        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

        [JsonPropertyName("FeNacimiento")] public string FeNacimiento { get; set; }
        [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
        [JsonPropertyName("NoWeb")] public string NoWeb { get; set; }
        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("NoCodigoPostal")] public string NoCodigoPostal { get; set; }
        [JsonPropertyName("NoUsuario")] public string NoUsuario { get; set; }
        [JsonPropertyName("NoClave")] public string NoClave { get; set; }
        [JsonPropertyName("FeAlta")] public string FeAlta { get; set; }





        [JsonPropertyName("NoNombreCompleto")]
        public string NoNombreCompleto
        {
            get
            {

                if (NoPersona != null)
                {
                    return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM);
                }
                else
                {
                    return null;
                }

            }
        }


    }


    public partial class PermisoModel
    {

        [JsonPropertyName("FlRegistraIngreso")] public int? FlRegistraIngreso { get; set; }


    }


}