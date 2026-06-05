using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkBlogMensaje : IUnitOfWork
    {
        int Insert(BlogMensajeEntity c);
        int Update(BlogMensajeEntity c);
        int Delete(BlogMensajeEntity c);
        BlogMensajeEntity GetById(BlogMensajeEntity c);
        IEnumerable<BlogMensajeEntity> GetAll(BlogMensajeEntity c);
    }
}