using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IMenuService
    {
        int Insert(MenuModel c);
        int Update(MenuModel c);
        int UpdateState(MenuModel c);
        int Delete(MenuModel c);
        IEnumerable<MenuModel> GetAll(MenuModel c);
        IEnumerable<MenuModel> GetAllActivo(MenuModel c);
        MenuModel GetById(MenuModel c);



    }
}
