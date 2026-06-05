using Mozo.Entity.Seguridad;

namespace Mozo.DaLogin.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPermiso : IUnitOfWork
    {
        PermisoEntity GetByUser(PermisoEntity c);
        PermisoEntity GetById(PermisoEntity c);
      
    }

}
