namespace Mozo.Entity.Maestro
{
    public partial class ParametroEntity : BaseEntity
    {

        public int? CoParametro { get; set; }
        public string NoCampo { get; set; }
        public int? NuOrden { get; set; }
        public string NoValor { get; set; }
        public string NoNombre { get; set; }
        public string NoSigla { get; set; }

    }
}