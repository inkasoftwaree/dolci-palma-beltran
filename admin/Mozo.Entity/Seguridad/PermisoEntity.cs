using System.Collections.Generic;
namespace Mozo.Entity.Seguridad
{

    public partial class PermisoEntity : BaseEntity
    {
        public int? CoIngreso { get; set; }
        public int? CoPermiso { get; set; }
        public int? CoPersona { get; set; }
        public string NoClaveNuevo { get; set; }
        public string FeCaduca { get; set; }
        public string NoUsuario { get; set; }
        public string NoClave { get; set; }
       
        public IEnumerable<ModuloUsuarioEntity> ModuloUsuarioCol { get; set; }

        public string NoCapcha { get; set; }
        public string NoCapchaSistema { get; set; }


        public string FeExpiracion { get; set; }
        public int? CoPerfil { get; set; }

        public int? CoLocal { get; set; }


          public string NoCelular { get; set; }

        public string NoTelefono { get; set; }
       public string NoCorreoClave { get; set; }

         public int? CoTipoDocumento { get; set; }

         public string NuDocumento { get; set; }
        public string NoPersona { get; set; }
        public string NoApellidoP { get; set; }
       public string NoApellidoM { get; set; }

        public string FeNacimiento { get; set; }
         public string NoEmpresa { get; set; }
        public string NoWeb { get; set; }
        public string NoDireccion { get; set; }
        public string NoCodigoPostal { get; set; }
     
       public string FeAlta { get; set; }


    }


    public partial class PermisoEntity
    {

        public int? FlRegistraIngreso { get; set; }


    }

}