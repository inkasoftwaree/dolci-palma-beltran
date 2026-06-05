using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class BlogMensajeMapper
    {
        public static BlogMensajeEntity Map(BlogMensajeModel dto)
        {
            return new BlogMensajeEntity()
            {                
                CoBlog = dto.CoBlog,
                CoBlogMensaje = dto.CoBlogMensaje,
                NoPersona = dto.NoPersona,
                NoMensaje = dto.NoMensaje,
                NoEmail = dto.NoEmail,

            }.SetValueDefault(dto);
        }

        public static BlogMensajeModel Map(BlogMensajeEntity dto)
        {
            return dto == null ? null : new BlogMensajeModel()
            {
                CoBlog = dto.CoBlog,
                CoBlogMensaje = dto.CoBlogMensaje,
                NoPersona = dto.NoPersona,
                NoMensaje = dto.NoMensaje,
                NoEmail = dto.NoEmail,

            }.SetValueDefault(dto);
        }


    }

}