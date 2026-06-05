using Mozo.Model;
using Mozo.Model.Empresa;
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
        int Insert(BlogModel c);
        int Update(BlogModel c);
        int UpdateState(BlogModel c);
        int Delete(BlogModel c);
        BlogModel GetById(BlogModel c);
        IEnumerable<BlogModel> GetAll(BlogModel c);

        int UpdateArchivo(BlogModel c);
        ArchivoModel GetByIdArchivo(BlogModel c);

    }
}