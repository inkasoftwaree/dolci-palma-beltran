using System.Collections.Generic;

namespace Mozo.Entity.Maestro
{
    public partial class PersonaEntity : BaseEntity
    {
        public int? CoModulo { get; set; }
        public string CoUbigeo { get; set; }
        public string NoDireccion { get; set; }
        public string NoAreaSigla { get; set; }
        
        public string NoProfesion { get; set; }
        public string NoCargo { get; set; }
        public string NoArea { get; set; }
        public string NoRubro { get; set; }
        public string NoCorreo { get; set; }
        public int? CoArea { get; set; }
        public int? CoProfesion { get; set; }
         public int? CoTipoPersona { get; set; }
        public List<TelCorEntity> TelCorCol { get; set; }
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
        public int? CoPersona { get; set; }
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

        public int? CoTipoDocumento { get; set; }
        public string NuDocumento { get; set; }

       public string NoPersona { get; set; }
         public string NoApellidoP { get; set; }
         public string NoApellidoM { get; set; }
      public string FeAlta { get; set; }
         public int? CoEstadoCivil { get; set; }
       public int? CoSexo { get; set; }
        public string FeNacimiento { get; set; }

        public int? CoPersonaPadre { get; set; }
         public string CoDepartamento { get; set; }
       public string CoProvincia { get; set; }
        public string CoDistrito { get; set; }
     
       public string NoDepartamento { get; set; }
      public string NoProvincia { get; set; }
         public string NoDistrito { get; set; }

    }


}