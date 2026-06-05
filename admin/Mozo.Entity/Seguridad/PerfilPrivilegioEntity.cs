namespace Mozo.Entity.Seguridad
{
    public class PerfilPrivilegioEntity : BaseEntity
    {
        public int? CoMenu { get; set; }
        public int? CoPaginaPadre { get; set; }
        public int? CoPerfil { get; set; }
        public int? CoPagina { get; set; }
        public int? CoModulo { get; set; }
        
    }
}