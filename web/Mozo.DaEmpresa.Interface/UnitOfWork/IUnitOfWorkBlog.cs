using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkBlog : IUnitOfWork
    {

        BlogEntity GetById(BlogEntity c);
        IEnumerable<BlogEntity> GetAll(BlogEntity c);
        IEnumerable<BlogEntity> GetAllLast(BlogEntity c);
        ArchivoEntity GetByIdArchivo(BlogEntity c);

    }
}