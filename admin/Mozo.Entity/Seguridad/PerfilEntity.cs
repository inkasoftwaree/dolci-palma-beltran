using System.Collections.Generic;

namespace Mozo.Entity.Seguridad
{

    public class PerfilEntity : BaseEntity
    {
        
             public int? CoModulo { get; set; }
        public int? CoPerfil { get; set; }
        public string NoPerfil { get; set; }
        public IEnumerable<PerfilPrivilegioEntity> PerfilPrivilegioCol { get; set; }

        
        public string NoModulo { get; set; }
         public string NoModuloDescripcion { get; set; }
    }
}