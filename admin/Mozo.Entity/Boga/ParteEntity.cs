namespace Mozo.Entity.Boga
{
    public class ParteEntity : BaseEntity
    {
        public int? CoExpediente { get; set; }
        public int? CoPersona { get; set; }

        
        public int? CoParte { get; set; }
        public int? CoTipoParte { get; set; }
        public int? NuOrden { get; set; }
        public string NoTipoParte { get; set; }

        public string NoParte { get; set; }

        //public  int?  CoPersona { get; set; }
    }
}