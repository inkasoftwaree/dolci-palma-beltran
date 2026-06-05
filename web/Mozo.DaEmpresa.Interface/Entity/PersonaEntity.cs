namespace Mozo.DaEmpresa.Interface.Entity
{
    public partial class PersonaEntity : BaseEntity
    {
        public string CoUbigeo { get; set; }
        public string NoDireccion { get; set; }

        public string NoProfesion { get; set; }
        public string NoCargo { get; set; }

        public string NoRubro { get; set; }
        public string NoCorreo { get; set; }
        public int? CoArea { get; set; }



        public int? CoProfesion { get; set; }

        //public List<TelCorEntity> TelCorCol { get; set; }
        public ArchivoEntity Archivo { get; set; }

        public string NoCodigoPostal { get; set; }
        public int? CoRubro { get; set; }
        public int? CoCargo { get; set; }
        public string NoWeb { get; set; }


        public string NoUrlFacebook { get; set; }
        public string NoUrlTwitter { get; set; }
        public string NoUrlYoutube { get; set; }
        public string NoUrlLinkedLn { get; set; }



        public string FeAltaFin { get; set; }
        public string FeAltaIni { get; set; }
        public string FeCaduca { get; set; }

        public int? CoProveedor
        {
            get { return CoPersona; }
        }

        public int? CoCliente
        {
            get { return CoPersona; }
        }
        public int? CoTrabajador
        {
            get { return CoPersona; }
        }




    }


}