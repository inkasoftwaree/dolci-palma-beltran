using System.Collections.Generic;
namespace Mozo.Entity.Seguridad
{

    public class PaginaEntity : BaseEntity
    {
      
        public string TxDescripcion { get; set; }
        public int? CoPagina { get; set; }
        public int? CoMenu { get; set; }

        public int? CoModulo { get; set; }
        public int? CoPersona { get; set; }
        public int? CoTipoPagina { get; set; }
        

        public int? CoPaginaPadre { get; set; }
        public int? CoArea { get; set; }
        public string NoControlador { get; set; }
        public string NoAccion { get; set; }
        public string NoMenu { get; set; }

        public string NoOpcion { get; set; }
        public int? NuOrden { get; set; }
        public string NoParametro { get; set; }

        public List<SubPaginaEntity> SubPaginaCol { get; set; }

        public string NoModulo { get; set; }
        public string NoModuloDescripcion { get; set; }
        public string NoArea { get; set; }
       


    }
}