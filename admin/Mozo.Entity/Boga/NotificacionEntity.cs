namespace Mozo.Entity.Boga
{
    public class NotificacionEntity : BaseEntity
    {
        public int? NuDocumento { get; set; }
        public int? NuAnnoDocumento { get; set; }

       
        public int? CoExpediente { get; set; }
        public int? CoNotificacion { get; set; }
        public int? CoDocumento { get; set; }
        public string TxDescripcion { get; set; }
        public string FeNotificacion { get; set; }
        public int? CoNotificado { get; set; }
        public string NoVinculo { get; set; }
        public string NoArchivo { get; set; }
        public string NoExtension { get; set; }
        public string NoNotificado { get; set; }
        public int? NuNotificacion { get; set; }
        public int? NuAnno { get; set; }


        public ArchivoEntity Archivo { get; set; }
    }
}