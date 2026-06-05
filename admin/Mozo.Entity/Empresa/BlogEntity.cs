namespace Mozo.Entity.Empresa
{
    public class BlogEntity : BaseEntity
    {
        public int? CoBlog { get; set; }

        public int? CoAutor { get; set; }
      public string NoServicio { get; set; }
       public string NoSubServicio { get; set; }
        public int? CoServicio { get; set; }
      public int? CoSubServicio { get; set; }
        public string NoTitulo { get; set; }
        public string FeBlog { get; set; }
        public string TxBlog { get; set; }
        public string NoIdeaCentral { get; set; }
      public string NoPersona { get; set; }
      public string NoApellidoP { get; set; }
       public string NoApellidoM { get; set; }

        public ArchivoEntity Archivo { get; set; }

    }
}