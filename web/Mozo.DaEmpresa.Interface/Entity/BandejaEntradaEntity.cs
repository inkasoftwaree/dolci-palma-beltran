///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.Entity
{
    public class BandejaEntradaEntity : BaseEntity
    {
        public string NoEtiqueta { get; set; }
        public int? CoEtiqueta { get; set; }

        public int? CoServicio { get; set; }
        public int? FlFavorito { get; set; }
        public int? CoBandejaEntrada { get; set; }
        public string NoEmail { get; set; }
        public string NoTelefono { get; set; }
        public string NoAsunto { get; set; }
        public string NoMensaje { get; set; }
    }
}