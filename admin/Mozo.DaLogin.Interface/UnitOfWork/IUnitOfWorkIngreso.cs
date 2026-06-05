using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaLogin.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkIngreso : IUnitOfWork
    {
        int Update(IngresoEntity c);
        IngresoEntity GetByIdActive(IngresoEntity c);
        int UpdateReNewToken(IngresoEntity c);
        int UpdateCloseToken(IngresoEntity c);
        int UpdateRevokeToken(IngresoEntity c);

    }

}
