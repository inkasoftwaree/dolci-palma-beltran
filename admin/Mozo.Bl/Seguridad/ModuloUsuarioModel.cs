using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public partial class ModuloUsuarioModel : BaseModel
    {
        [JsonPropertyName("CoModuloUsuario")] public int? CoModuloUsuario { get; set; }
        [JsonPropertyName("CoPerfil")] public int? CoPerfil { get; set; }

        [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }

        
        [JsonPropertyName("FeExpiracion")] public string FeExpiracion { get; set; }
        [JsonPropertyName("NoPerfil")] public string NoPerfil { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("TxConfiguracion")] public string TxConfiguracion { get; set; }
        [JsonPropertyName("NoCarpetaVirtual")] public string NoCarpetaVirtual { get; set; }
        [JsonPropertyName("MenuCol")] public List<MenuModel> MenuCol { get; set; }
        [JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
        [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }

        [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
        [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
        [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }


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

        public static readonly string ICON_DEFAULT_MODULO = "flaticon-layer";
        private string _NoIcono;
        [JsonPropertyName("NoIcono")]
        public string NoIcono
        {
            get
            {

                return _NoIcono == null ? ICON_DEFAULT_MODULO : _NoIcono;
            }
            set
            {
                _NoIcono = value;
            }
        }

    }
}