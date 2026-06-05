namespace Mozo.DaEmpresa.Interface.Entity
{
    public class BaseEntity
    {

        public int? CoEmpresa { get; set; }
        public int? CoEstadoPagina { get; set; }

        public string NoEstReg { get; set; }
        public int? CoSitReg { get; set; }

        public string CoDepartamento { get; set; }

        public string CoProvincia { get; set; }
        public string CoDistrito { get; set; }

        public string NoDepartamento { get; set; }
        public string NoProvincia { get; set; }
        public string NoDistrito { get; set; }
        public int? CoModulo { get; set; }
        public string NoModulo { get; set; }

        public string NoArea { get; set; }
        public string NoAreaSigla { get; set; }

        public string NoModuloDescripcion { get; set; }

        public string NoUsuario { get; set; }

        public string FlSitReg { get; set; }
        public string FeCre { get; set; }

        public string NoClave { get; set; }

        public int? CoEstReg { get; set; }


        public int? CoTipoDocumento { get; set; }

        public string FeDocumento { get; set; }
        public string NuDocumento { get; set; }

        //Propiedades de la Persona
        public string NoPersona { get; set; }
        public string NoApellidoP { get; set; }
        public string NoApellidoM { get; set; }

        public string FeAlta { get; set; }
        public int? CoEstadoCivil { get; set; }
        public int? CoSexo { get; set; }


        public int? CoPersona { get; set; }
        public int? CoPersonaPadre { get; set; }
        public string FeNacimiento { get; set; }






        public string NoCompletoProveedor { get; set; }

        public string NoCompletoTrabajador { get; set; }
        public string NoCompletoCliente { get; set; }
        public string NoCompletoInquilino { get; set; }
        public string NoTipoDocumentoSiglaInquilino { get; set; }
        public string NuDocumentoInquilino { get; set; }

        public string NoCompletoPropietario { get; set; }

        public string NoTipoDocumentoSiglaPropietario { get; set; }
        public string NuDocumentoPropietario { get; set; }
        public string NoTipoDocumento { get; set; }
        public string NoTipoDocumentoSigla { get; set; }


        public int? CoTipoPersona { get; set; }
        public int? CoTipoPagina { get; set; }


        public int? NuPageIndex { get; set; }
        public int? NuPageSize { get; set; }
        public int? NuRegistro { get; set; }
        public int? NuRow { get; set; }



    }




}