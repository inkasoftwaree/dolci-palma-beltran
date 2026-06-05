namespace Mozo.Entity.Maestro
{
    public class TipoPersonaEntity : BaseEntity
    {
        public int? CoModulo { get; set; }
        public int? CoTipoPersona { get; set; }
        public int? CoPersona { get; set; }
        public string NoTipoPersona { get; set; }
       
     public string NoModulo { get; set; }
         public string NoModuloDescripcion { get; set; }
    }
}