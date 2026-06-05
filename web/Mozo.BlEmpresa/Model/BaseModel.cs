using System;
using System.Text.Json.Serialization;

namespace Mozo.BlEmpresa.Model
{
    [Serializable()]
    public class BaseModel
    {
        [JsonPropertyName("ActivePage")] public int? ActivePage { get; set; }
        [JsonPropertyName("CoEmpresa")] public int? CoEmpresa { get; set; }
        [JsonPropertyName("CoEstadoPagina")] public int? CoEstadoPagina { get; set; }
        [JsonPropertyName("NoFuncion")] public string NoFuncion { get; set; }
        [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }

        [JsonPropertyName("CoTabEmpresa")] public int? CoTabEmpresa { get; set; }
        [JsonPropertyName("CoTabPermiso")] public int? CoTabPermiso { get; set; }
        [JsonPropertyName("NoEstReg")] public string NoEstReg { get; set; }
        [JsonPropertyName("CoSitReg")] public int? CoSitReg { get; set; }
        [JsonPropertyName("CoUsuario")] public int? CoUsuario { get; set; }

        [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
        [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
        [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }

        [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
        [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
        [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoArea")] public string NoArea { get; set; }
        [JsonPropertyName("NoAreaSigla")] public string NoAreaSigla { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }

        //
        [JsonPropertyName("NuRegistro")] public int? NuRegistro { get; set; }
        [JsonPropertyName("NoUsuario")] public string NoUsuario { get; set; }
        [JsonPropertyName("NoClave")] public string NoClave { get; set; }

        [JsonPropertyName("CoEstReg")] public int? CoEstReg { get; set; }
        [JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }
        [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
        [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }

        //Propiedades de la Persona
        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

        [JsonPropertyName("FeAlta")] public string FeAlta { get; set; }
        [JsonPropertyName("CoEstadoCivil")] public int? CoEstadoCivil { get; set; }
        [JsonPropertyName("CoSexo")] public int? CoSexo { get; set; }
        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
        [JsonPropertyName("CoPersonaPadre")] public int? CoPersonaPadre { get; set; }
        [JsonPropertyName("FeNacimiento")] public string FeNacimiento { get; set; }

        public string NoNombreCompleto
        {
            get
            {
                return NoPersona != null || NoApellidoP != null || NoApellidoM != null ? string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM) : null;

            }
        }



        [JsonPropertyName("NoCompletoProveedor")] public string NoCompletoProveedor { get; set; }

        [JsonPropertyName("NoCompletoTrabajador")] public string NoCompletoTrabajador { get; set; }
        [JsonPropertyName("NoCompletoCliente")] public string NoCompletoCliente { get; set; }
        [JsonPropertyName("NoCompletoInquilino")] public string NoCompletoInquilino { get; set; }
        [JsonPropertyName("NoTipoDocumentoSiglaInquilino")] public string NoTipoDocumentoSiglaInquilino { get; set; }
        [JsonPropertyName("NuDocumentoInquilino")] public string NuDocumentoInquilino { get; set; }

        [JsonPropertyName("NoCompletoPropietario")] public string NoCompletoPropietario { get; set; }

        [JsonPropertyName("NoTipoDocumentoSiglaPropietario")] public string NoTipoDocumentoSiglaPropietario { get; set; }
        [JsonPropertyName("NuDocumentoPropietario")] public string NuDocumentoPropietario { get; set; }
        [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }
        [JsonPropertyName("NoTipoDocumentoSigla")] public string NoTipoDocumentoSigla { get; set; }


        [JsonPropertyName("CoTipoPersona")] public int? CoTipoPersona { get; set; }
        [JsonPropertyName("CoTipoPagina")] public int? CoTipoPagina { get; set; }



        [JsonPropertyName("FeCre")] public string FeCre { get; set; }

        [JsonPropertyName("FlSitReg")] public string FlSitReg { get; set; }

        [JsonPropertyName("NuPageIndex")] public int? NuPageIndex { get; set; }
        [JsonPropertyName("NuPageSize")] public int? NuPageSize { get; set; }
        [JsonPropertyName("NuRow")] public int? NuRow { get; set; }





    }




}