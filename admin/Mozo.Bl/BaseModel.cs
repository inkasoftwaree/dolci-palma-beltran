using System;
using System.Security.Claims;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model
{
    [Serializable()]
    public class BaseModel
    {
        //GlobalSessionl User { get; set; }
        //**Begin Login**//
        [BasicAttr()] [JsonPropertyName("CoEmpresa")] public int? CoEmpresa { get; set; }
        [JsonPropertyName("CoUsuarioLogin")] public int? CoUsuarioLogin { get; set; }

        //**End Login**//
        //**Begin Audity**//
        [JsonPropertyName("FeCre")] public string FeCre { get; set; }
        [JsonPropertyName("FlSitReg")] public string FlSitReg { get; set; }
        [JsonPropertyName("CoEstReg")] public int? CoEstReg { get; set; }
        [JsonPropertyName("NoEstReg")] public string NoEstReg { get; set; }
        //**End Audity**//

        //**Begin State**//
        [BasicAttr()] [JsonPropertyName("CoEstadoPagina")] public int CoEstadoPagina { get; set; }
        [JsonPropertyName("NoFuncion")] public string NoFuncion { get; set; }
        //**End State**//


        //**Others**//
        [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }
        [JsonPropertyName("NoTipoDocumentoSigla")] public string NoTipoDocumentoSigla { get; set; }
        [JsonPropertyName("NoExtension")] public string NoExtension { get; set; }

        //**Begin Paging**//

        private int? pageSize;
        [JsonPropertyName("PageSize")]
        public int? PageSize
        {

            get
            {
                if (pageSize == null)
                {
                    return 10;
                }
                else
                {
                    return pageSize;
                }
            }
            set
            {
                pageSize = value;
            }
        }

        private int? pageIndex;
        [JsonPropertyName("PageIndex")]
        public int? PageIndex
        {

            get
            {
                if (pageIndex == null)
                {
                    return 0;
                }
                else
                {
                    return pageIndex;
                }
            }
            set
            {
                pageIndex = value;
            }
        }

        //[JsonPropertyName("PageSize")] public int? PageSize { get; set; }
        //[JsonPropertyName("PageIndex")] public int? PageIndex { get; set; }
        [JsonPropertyName("RowsCount")] public int? RowsCount { get; set; }
        //**End Paging**//

    }




}