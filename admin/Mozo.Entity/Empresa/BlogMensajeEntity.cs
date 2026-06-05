namespace Mozo.Entity.Empresa
{
    public class BlogMensajeEntity : BaseEntity
    {
        public int? CoBlog { get; set; }
        public int? CoBlogMensaje { get; set; }
        public string NoMensaje { get; set; }
        public string NoEmail { get; set; }

        public string NoPersona { get; set; }
         public string NoApellidoP { get; set; }
       public string NoApellidoM { get; set; }

    }
}