using System;
using System.Collections.Generic;
using System.Text;

namespace Mozo.Entity
{
    public class BaseEntity
    {
        //**Begin Login**//
        public int? CoEmpresa { get; set; }
        public int? CoUsuarioLogin { get; set; }
        //**End Login**//

        //**Begin Audity**//
        public string FeCre { get; set; }
        public string FlSitReg { get; set; }
        public int? CoEstReg { get; set; }
        public string NoEstReg { get; set; }
        //**End Audity**//

        //**Begin State**//
        public int CoEstadoPagina { get; set; }
        public int? NuPagina { get; set; }
        public string NoFuncion { get; set; }
        //**End State**//

        //**Begin Other**//
        public string NoTipoDocumento { get; set; }
        public string NoTipoDocumentoSigla { get; set; }
        public string NoExtension { get; set; }
        //**End Other**//

        //**Begin Paging**//
        public int? PageSize { get; set; }
        public int? PageIndex { get; set; }
        public int? RowsCount { get; set; }
        //**End Paging**//


    }

}
