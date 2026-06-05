using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppLogin.Interface.Service
{
    public interface IIngresoService
    {
        int Update(IngresoModel c);
        IngresoModel GetByIdActive(IngresoModel c);
        int UpdateReNewToken(IngresoModel c);
        int UpdateCloseToken(IngresoModel c);
        int UpdateRevokeToken(IngresoModel c);


    }
}
