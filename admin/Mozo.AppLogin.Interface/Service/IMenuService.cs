using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppLogin.Interface.Service
{
    public interface IMenuService
    {
        IEnumerable<MenuModel> _GetAll(MenuModel c);

    }
}
