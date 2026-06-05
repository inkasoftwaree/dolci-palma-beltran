namespace Mozo.Entity.Boga
{
    public class MovimientoEstadoEntity : BaseEntity
    {       
        public int? CoExpediente { get; set; }
        public int? CoMovimientoEstado { get; set; }
        public int? CoEstadoAnterior { get; set; }
        public int? CoEstadoActual { get; set; }
        public string FeMovimientoEstado { get; set; }


        public string NoEstadoAnterior { get; set; }

        public string NoEstadoActual { get; set; }
    }
}