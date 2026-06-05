namespace Mozo.DaEmpresa.Interface.Entity
{
    public partial class TipoEntity : BaseEntity
    {


        public string TxDescripcion { get; set; }
        public int? CoTipo { get; set; }
        public int? CoSubTipo { get; set; }
        public string NoTipo { get; set; }
        public string NoSubTipo { get; set; }
        public int? CoGrupo { get; set; }
        public int? CoSubCoGrupo { get; set; }
        public string NoSigla { get; set; }
        public int? FlDefault { get; set; }
        public int? NuOrden { get; set; }
        public int? NuSubOrden { get; set; }

        public string NoIcono { get; set; }

    }

}