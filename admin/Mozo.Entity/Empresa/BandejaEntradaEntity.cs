namespace Mozo.Entity.Empresa
{
    public class BandejaEntradaEntity : BaseEntity
    {
        public string NoEtiqueta { get; set; }
        public int? CoEtiqueta { get; set; }
        public int? FlFavorito { get; set; }

        public int? CoServicio { get; set; }
        public string NoServicioPadre { get; set; }

        public string NoServicio { get; set; }

        public int? CoBandejaEntrada { get; set; }
        public string NoEmail { get; set; }
        public string NoTelefono { get; set; }
        public string NoAsunto { get; set; }
        public string NoMensaje { get; set; }

      public string NoPersona { get; set; }
        public string NoApellidoP { get; set; }
       public string NoApellidoM { get; set; }

    }
}