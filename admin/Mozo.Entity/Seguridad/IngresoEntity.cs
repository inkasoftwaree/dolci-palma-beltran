using System.Collections.Generic;

namespace Mozo.Entity.Seguridad
{
    public partial class IngresoEntity : BaseEntity
    {
        public int? CoIngreso { get; set; }
        public int? CoPermiso { get; set; }
        public int? CoPersona { get; set; }
      public long? FeUtcIngreso { get; set; }
       public long? FeUtcSalida { get; set; }
        public string NoIp { get; set; }

         public string NoRefreshToken { get; set; }

    }
}