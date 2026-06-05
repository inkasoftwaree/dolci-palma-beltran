namespace Mozo.Entity.Empresa
{
    public class HorarioEntity : BaseEntity
    {
        public int? CoHorario { get; set; }
        public int? CoDia { get; set; }
        public string HoInicio { get; set; }
        public string HoFinal { get; set; }
        public string NoDia { get; set; }
    }
}