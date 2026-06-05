///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.Entity
{
    public class BlogMensajeEntity : BaseEntity
    {
        public int? CoBlog { get; set; }
        public int? CoBlogMensaje { get; set; }
        public string NoMensaje { get; set; }
        public string NoEmail { get; set; }
    }
}