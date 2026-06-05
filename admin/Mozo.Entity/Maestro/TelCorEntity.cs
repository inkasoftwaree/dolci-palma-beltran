namespace Mozo.Entity.Maestro
{
    public partial class TelCorEntity : BaseEntity
    {
       public int? CoTelCor { get; set; }
        public int? CoTipoTelCor { get; set; }
        public string NoTipoTelCor { get; set; }
         public int? CoClasificacion { get; set; }
        public string NoTelCor { get; set; }
         public int? CoPersona { get; set; }
        

    }
}