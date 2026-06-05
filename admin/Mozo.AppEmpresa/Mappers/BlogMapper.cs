using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Empresa;
using Mozo.Model;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class BlogMapper
    {
        public static BlogEntity Map(BlogModel dto)
        {
            return new BlogEntity()
            {
                NoServicio = dto.NoServicio,
                NoSubServicio = dto.NoSubServicio,
                FeBlog = dto.FeBlog,
                CoBlog = dto.CoBlog,
                CoServicio = dto.CoServicio,
                CoSubServicio = dto.CoSubServicio,
                NoTitulo = dto.NoTitulo,
                TxBlog = dto.TxBlog,
                CoAutor = dto.CoAutor,
                NoIdeaCentral = dto.NoIdeaCentral,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,

                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

              
            }.SetValueDefault(dto);
        }

        public static BlogModel Map(BlogEntity dto)
        {
            return dto == null ? null : new BlogModel()
            {
                NoServicio = dto.NoServicio,
                NoSubServicio = dto.NoSubServicio,                
                FeBlog = dto.FeBlog,              
                CoBlog = dto.CoBlog,
                CoServicio = dto.CoServicio,
                CoSubServicio = dto.CoSubServicio,
                NoTitulo = dto.NoTitulo,
                TxBlog = dto.TxBlog,
                CoAutor = dto.CoAutor,
                NoIdeaCentral = dto.NoIdeaCentral,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },


            }.SetValueDefault(dto);
        }


    }
}