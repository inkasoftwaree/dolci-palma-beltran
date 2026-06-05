using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaLogin.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkMenu : IUnitOfWork
    {
        IEnumerable<MenuEntity> GetAll(MenuEntity c);
    }

}
