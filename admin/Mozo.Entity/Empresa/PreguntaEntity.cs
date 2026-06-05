namespace Mozo.Entity.Empresa
{
    public class PreguntaEntity : BaseEntity
    {
        public int? NuOrden { get; set; }
        public int? CoPregunta { get; set; }
        public string NoPregunta { get; set; }
        public string NoRespuesta { get; set; }
    }
}