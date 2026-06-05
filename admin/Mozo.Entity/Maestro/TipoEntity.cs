namespace Mozo.Entity.Maestro
{
    public partial class TipoEntity : BaseEntity
    {
        public int? CoSubTipo { get; set; }

        public string TxDescripcion { get; set; }
        public string NoIcono { get; set; }
        public int? NuSubOrden { get; set; }

        public string NoSubTipo { get; set; }
        public string NoModulo { get; set; }
        public string NoModuloDescripcion { get; set; }
        
             public int? CoModulo { get; set; }
        public int? CoTipo { get; set; }
        public string NoTipo { get; set; }
        public int? CoGrupo { get; set; }
        public int? CoGrupoPadre { get; set; }

        public int? CoTipoPadre { get; set; }
        public string NoGrupoPadre { get; set; }
        public string NoTipoPadre { get; set; }

        public string NoSigla { get; set; }
        public int? FlDefault { get; set; }
        public int? NuOrden { get; set; }
        public string NoArchivo { get; set; }
        public string NoArchivoFormato { get; set; }


        public int? QtHijo { get; set; }

        public string NoGrupo { get; set; }

    }

}