using System.Collections.Generic;
namespace Mozo.Entity.Seguridad
{
    public partial class ModuloEntity : BaseEntity
    {
        public string NoCarpetaVirtual { get; set; }
        public string NoIcono { get; set; }

        public List<PerfilEntity> PerfilCol { get; set; }

        public int? NuOrden { get; set; }
        public int? CoModulo { get; set; }
        
        public int? FlArea { get; set; }

        public string NoModulo { get; set; }
        public string NoArea { get; set; }
        public string NoModuloDescripcion { get; set; }
      

    }
}