using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mozo.Model.Seguridad
{
    [Serializable()]
    public class ModuloModel : BaseModel
    {
        [JsonPropertyName("NoCarpetaVirtual")] public string NoCarpetaVirtual { get; set; }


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


        //<img src="assets/media/svg/icons/Layout/Layout-4-blocks.svg"/>
        [JsonPropertyName("PerfilCol")] public IEnumerable<PerfilModel> PerfilCol { get; set; }

        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

        [JsonPropertyName("FlArea")] public int? FlArea { get; set; }

        [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
        [JsonPropertyName("NoArea")] public string NoArea { get; set; }

        [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }
        [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }

     

    }
}