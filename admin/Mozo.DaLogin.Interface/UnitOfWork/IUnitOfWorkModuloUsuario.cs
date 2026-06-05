using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaLogin.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkModuloUsuario : IUnitOfWork
    {
        ModuloUsuarioEntity GetById(ModuloUsuarioEntity c);
        IEnumerable<ModuloUsuarioEntity> GetAllPersona(ModuloUsuarioEntity c);

    }

}
