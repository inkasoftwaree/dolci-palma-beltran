using Mozo.BlEmpresa.Model;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Interface.Service
{
    public interface IBlogMensajeService
    {
        int Insert(BlogMensajeModel c);
        int Update(BlogMensajeModel c);
        int Delete(BlogMensajeModel c);
        BlogMensajeModel GetById(BlogMensajeModel c);
        IEnumerable<BlogMensajeModel> GetAll(BlogMensajeModel c);
    }
}