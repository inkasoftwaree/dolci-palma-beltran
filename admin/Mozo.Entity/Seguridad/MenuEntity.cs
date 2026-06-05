using System.Collections.Generic;

namespace Mozo.Entity.Seguridad
{

    public partial class MenuEntity : BaseEntity
    {
        
             public int? CoModulo { get; set; }
        public int? CoPersona { get; set; }
        public int? NuOrden { get; set; }
        public int? CoMenu { get; set; }
        public string NoMenu { get; set; }

        public List<PaginaEntity> PaginalCol { get; set; }
        public List<PaginaFlotanteEntity> PaginaFlotanteCol { get; set; }

        public List<ServicioWebEntity> ServicioWebCol { get; set; }

       
       public string NoModulo { get; set; }
        public string NoModuloDescripcion { get; set; }

    }
}