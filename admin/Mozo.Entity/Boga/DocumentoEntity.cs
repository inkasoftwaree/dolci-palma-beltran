namespace Mozo.Entity.Boga
{
    public class DocumentoEntity : BaseEntity
    {
        public string NoArchivo { get; set; }
        public string NoExtension { get; set; }
        public string FeDocumento { get; set; }
        

        public int? NuDocumento { get; set; }
        public int? NuAnno { get; set; }
      
        public int? CoExpediente { get; set; }
        public int? CoDocumento { get; set; }
        // public string FeDocumento { get; set; }
        public int? CoTipoDocumento { get; set; }
        public string TxAsunto { get; set; }
        // public string NoTipoDocumento { get; set; }
        public ArchivoEntity Archivo { get; set; }
    }
}