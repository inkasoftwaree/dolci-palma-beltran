namespace Mozo.Entity.Maestro
{
    public partial class TipoGeneralEntity : BaseEntity
    {

        public string TxDescripcion { get; set; }
        public int? CoTipo { get; set; }
        public string NoTipo { get; set; }
        public int? CoGrupo { get; set; }

        public string NoSigla { get; set; }
        public int? FlDefault { get; set; }
        public int? NuOrden { get; set; }
       public int? CoModulo { get; set; }

    }

}