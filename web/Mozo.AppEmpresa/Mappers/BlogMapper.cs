using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Global;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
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
                FeBlog = dto.FeBlog.FechaBd(),
                CoEmpresa = dto.CoEmpresa,
                CoBlog = dto.CoBlog,
                CoAreaEstudio = dto.CoAreaEstudio,
                NoTitulo = dto.NoTitulo,
                TxBlog = dto.TxBlog,
                CoAutor = dto.CoAutor,
                NoIdeaCentral = dto.NoIdeaCentral,

                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                CoEstReg = dto.CoEstReg,

                NuPageSize = dto.NuPageSize,
                NuPageIndex = dto.NuPageIndex,
                NuRow = dto.NuRow,

                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }

            };
        }

        public static BlogModel Map(BlogEntity dto)
        {
            return new BlogModel()
            {
                NoServicio = dto.NoServicio,
                NoSubServicio = dto.NoSubServicio,
                FeBlog = dto.FeBlog,
                CoEmpresa = dto.CoEmpresa,
                CoBlog = dto.CoBlog,
                CoAreaEstudio = dto.CoAreaEstudio,
                NoTitulo = dto.NoTitulo,
                TxBlog = dto.TxBlog,
                CoAutor = dto.CoAutor,
                NoIdeaCentral = dto.NoIdeaCentral,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                CoEstReg = dto.CoEstReg,

                NuPageSize = dto.NuPageSize,
                NuPageIndex = dto.NuPageIndex,
                NuRow = dto.NuRow,

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }

            };
        }


    }
}