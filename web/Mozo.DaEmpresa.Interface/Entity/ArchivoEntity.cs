///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.DaEmpresa.Interface.Entity
{
    public class ArchivoEntity
    {
        public string NoArchivo { get; set; }
        public string NoExtension { get; set; }
        public int? NuTamano { get; set; }
        public byte[] BlArchivo { get; set; }

    }

}