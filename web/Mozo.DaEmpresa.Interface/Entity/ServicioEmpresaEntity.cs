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
    public class ServicioEmpresaEntity : BaseEntity
    {
        public int? CoServicioEmpresa { get; set; }
        public int? NuOrden { get; set; }
        public int? NuSubOrden { get; set; }
        public int? CoServicio { get; set; }
        public int? CoServicioPadre { get; set; }


        public int? FlMuestraImagen { get; set; }
        public string TxDescripcionServicio { get; set; }
        public string NoServicioPadre { get; set; }
        public string NoServicio { get; set; }
        public ArchivoEntity Archivo { get; set; }
    }
}