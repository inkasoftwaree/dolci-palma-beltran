using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace Mozo.AppLogin.Service
{
    public partial class MenuService : IMenuService
    {
        private IUnitOfWorkMenu _unitOfWork;

        public MenuService(IUnitOfWorkMenu unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<MenuModel> _GetAll(MenuModel c)
        {
            var result = _unitOfWork.GetAll(MenuMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(MenuMapper.Map);
        }


    }
}