///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.Entity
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