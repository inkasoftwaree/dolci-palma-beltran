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
    public class EmpresaEntity : BaseEntity
    {

        public string NoEmpresa { get; set; }
        public string NoCorreo { get; set; }
        public string NoVision { get; set; }
        public string NoMision { get; set; }
        public string TxQuienSoy { get; set; }
        public string NoDireccion { get; set; }
        public string CoUbigeo { get; set; }
        public string NoTelefono { get; set; }
        public string NoCelular { get; set; }
        public string NoUrl { get; set; }
        public string NoUrlFacebook { get; set; }
        public string NoUrlTwitter { get; set; }
        public string NoUrlYoutube { get; set; }
        public string NoUrlLinkedLn { get; set; }
        public ArchivoEntity Archivo { get; set; }
        //otros des pues ver y borrar


    }
}