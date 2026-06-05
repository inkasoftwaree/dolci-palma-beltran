using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPermiso : IUnitOfWork
    {
        int Insert(PermisoEntity c);
        int Update(PermisoEntity c);
        int UpdatePassword(PermisoEntity c);
        int UpdateState(PermisoEntity c);
        IEnumerable<PermisoEntity> GetAllActivo(PermisoEntity c);
        PermisoEntity GetById(PermisoEntity c);
        IEnumerable<PermisoEntity> GetAll(PermisoEntity c);

    }

}
