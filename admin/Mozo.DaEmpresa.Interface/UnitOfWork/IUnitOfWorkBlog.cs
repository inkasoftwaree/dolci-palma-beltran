using Mozo.Entity;
using Mozo.Entity.Empresa;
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
        int Insert(BlogEntity c);
        int Update(BlogEntity c);
        int UpdateState(BlogEntity c);
        int Delete(BlogEntity c);
        BlogEntity GetById(BlogEntity c);
        IEnumerable<BlogEntity> GetAll(BlogEntity c);
        int UpdateArchivo(BlogEntity c);
        ArchivoEntity GetByIdArchivo(BlogEntity c);

    }
}