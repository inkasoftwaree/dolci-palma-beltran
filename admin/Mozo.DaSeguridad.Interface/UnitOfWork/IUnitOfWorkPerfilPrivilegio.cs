using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPerfilPrivilegio : IUnitOfWork
    {
        int Insert(PerfilPrivilegioEntity c);
        int Delete(PerfilPrivilegioEntity c);
        IEnumerable<PerfilPrivilegioEntity> GetAll(PerfilPrivilegioEntity c);



    }

}
