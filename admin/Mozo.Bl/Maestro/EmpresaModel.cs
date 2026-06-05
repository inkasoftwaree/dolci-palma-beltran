using Mozo.Model.Empresa;
using Mozo.Model.Seguridad;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.Maestro
{
    [Serializable()]
    public class EmpresaModel : BaseModel
    {

        //[JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
     
        [JsonPropertyName("NoCorreoClave")] public string NoCorreoClave { get; set; }
        [JsonPropertyName("NoVision")] public string NoVision { get; set; }
        [JsonPropertyName("NoMision")] public string NoMision { get; set; }
        [JsonPropertyName("TxQuienSoy")] public string TxQuienSoy { get; set; }
       
        [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
        [JsonPropertyName("NoCelular")] public string NoCelular { get; set; }
        [JsonPropertyName("NoUrl")] public string NoUrl { get; set; }
        [JsonPropertyName("NoUrlFacebook")] public string NoUrlFacebook { get; set; }
        [JsonPropertyName("NoUrlTwitter")] public string NoUrlTwitter { get; set; }
        [JsonPropertyName("NoUrlYoutube")] public string NoUrlYoutube { get; set; }
        [JsonPropertyName("NoUrlLinkedLn")] public string NoUrlLinkedLn { get; set; }


        [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }


        [JsonPropertyName("EmpresaModuloCol")] public List<EmpresaModuloModel> EmpresaModuloCol { get; set; }

        [JsonPropertyName("HorarioCol")] public IEnumerable<HorarioModel> HorarioCol { get; set; }

        
          [JsonPropertyName("FlModuloMaestros")] public int? FlModuloMaestros { get; set; }
        [JsonPropertyName("FlModuloCondominio")] public int? FlModuloCondominio { get; set; }
        [JsonPropertyName("FlModuloGastoPersonales")] public int? FlModuloGastoPersonales { get; set; }
        [JsonPropertyName("FlModuloSoporte")] public int? FlModuloSoporte { get; set; }

        [JsonPropertyName("CoTabEmpresa")] public int? CoTabEmpresa { get; set; }

        [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
        [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
        [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
        [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
        [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
        [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
        [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
        [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
        [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
        [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }


        [JsonPropertyName("FlModuloGastoPersonalesPerfilRegistrador")]
        public int? FlModuloGastoPersonalesPerfilRegistrador
        {
            get
            {
                return 8;
            }
        }

        [JsonPropertyName("FlModuloCondominioPerfilRegistrador")]
        public int? FlModuloCondominioPerfilRegistrador
        {
            get
            {
                return 3;
            }
        }

        [JsonPropertyName("FlModuloSoportePerfilRegistrador")]
        public int? FlModuloSoportePerfilRegistrador
        {
            get
            {
                return 5;
            }
        }


    }


    //[Serializable()]
    //public class EmpresaModulo2
    //{

    //    [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
    //    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }


    //}


}