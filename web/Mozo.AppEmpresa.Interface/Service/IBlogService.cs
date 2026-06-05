using Mozo.BlEmpresa.Model;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Interface.Service
{
    public interface IBlogService
    {
        BlogModel GetById(BlogModel c);
        IEnumerable<BlogModel> GetAll(BlogModel c);
        IEnumerable<BlogModel> GetAllLast(BlogModel c);
        ArchivoModel GetByIdArchivo(BlogModel c);

    }
}