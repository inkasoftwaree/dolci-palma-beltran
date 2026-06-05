namespace Mozo.Entity.Empresa
{
    public partial class  ServicioEmpresaEntity : BaseEntity
    {

        public int? CoServicioEmpresa { get; set; }
        public int? CoServicio { get; set; }
        public int? CoSubServicio { get; set; }
        public int? FlMuestraImagen { get; set; }
        public string TxDescripcionServicio { get; set; }
        public string NoServicio { get; set; }
        public string NoSubServicio { get; set; }
        public ArchivoEntity Archivo { get; set; }
    }

    public partial class ServicioEmpresaEntity : BaseEntity
    {

        public int? NuOrden { get; set; }
        public int? NuSubOrden { get; set; }
       
    }

}