namespace Mozo.Entity.Empresa
{
    public class ClienteEntity : BaseEntity
    {
        public int? CoCliente { get; set; }
        public string NoCliente { get; set; }
        public string NoCargo { get; set; }
        public string TxOpinion { get; set; }
        public ArchivoEntity Archivo { get; set; }
        public int? FlOpinion { get; set; }

    }
}