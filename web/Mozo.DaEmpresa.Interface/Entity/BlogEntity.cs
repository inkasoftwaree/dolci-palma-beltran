///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.Entity
{
    public class BlogEntity : BaseEntity
    {

        public int? CoAutor { get; set; }

        public string NoIdeaCentral { get; set; }
        public int? CoBlog { get; set; }
        public int? CoAreaEstudio { get; set; }
        public string NoServicio { get; set; }
        public string NoSubServicio { get; set; }
        public string NoTitulo { get; set; }
        public string FeBlog { get; set; }
        public string TxBlog { get; set; }

        public ArchivoEntity Archivo { get; set; }

    }
}