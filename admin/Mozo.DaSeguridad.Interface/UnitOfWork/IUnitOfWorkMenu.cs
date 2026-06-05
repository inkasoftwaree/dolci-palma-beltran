using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkMenu : IUnitOfWork
    {
        int Insert(MenuEntity c);
        int Update(MenuEntity c);
        int UpdateState(MenuEntity c);
        int Delete(MenuEntity c);
        IEnumerable<MenuEntity> GetAll(MenuEntity c);
        IEnumerable<MenuEntity> GetAllActivo(MenuEntity c);
        MenuEntity GetById(MenuEntity c);





    }

}
