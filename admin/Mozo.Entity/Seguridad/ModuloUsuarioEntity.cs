using System.Collections.Generic;
namespace Mozo.Entity.Seguridad
{

    public partial class ModuloUsuarioEntity : BaseEntity
    {

        public int? CoModulo { get; set; }
       
        public int? CoPersona { get; set; }
        public int? CoModuloUsuario { get; set; }
        public int? CoPerfil { get; set; }
        public string FeExpiracion { get; set; }
        public string NoPerfil { get; set; }
        public int? NuOrden { get; set; }
        public string TxConfiguracion { get; set; }
        public string NoCarpetaVirtual { get; set; }
        public List<MenuEntity> MenuCol { get; set; }
        public int? CoGrupo { get; set; }
        public string NoGrupo { get; set; }

        public string NoIcono { get; set; }

       public string NoPersona { get; set; }
         public string NoApellidoP { get; set; }
        public string NoApellidoM { get; set; }
         public string NoModuloDescripcion { get; set; }
         public string NoModulo { get; set; }
       


    }
}