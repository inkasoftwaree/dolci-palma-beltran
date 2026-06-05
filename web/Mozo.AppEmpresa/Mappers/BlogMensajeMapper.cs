using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Mappers
{
    public static class BlogMensajeMapper
    {
        public static BlogMensajeEntity Map(BlogMensajeModel dto)
        {
            return new BlogMensajeEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoBlog = dto.CoBlog,
                CoBlogMensaje = dto.CoBlogMensaje,
                NoPersona = dto.NoPersona,
                NoMensaje = dto.NoMensaje,
                NoEmail = dto.NoEmail,
                CoEstReg = dto.CoEstReg,
                FeCre = dto.FeCre,

            };
        }

        public static BlogMensajeModel Map(BlogMensajeEntity dto)
        {
            return new BlogMensajeModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoBlog = dto.CoBlog,
                CoBlogMensaje = dto.CoBlogMensaje,
                NoPersona = dto.NoPersona,
                NoMensaje = dto.NoMensaje,
                NoEmail = dto.NoEmail,
                CoEstReg = dto.CoEstReg,
                FeCre = dto.FeCre,
            };
        }


    }
}