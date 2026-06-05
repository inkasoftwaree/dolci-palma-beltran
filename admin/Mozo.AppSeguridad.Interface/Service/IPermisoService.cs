using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IPermisoService
    {
        int Insert(PermisoModel c);
        int Update(PermisoModel c);
        int UpdatePassword(PermisoModel c);
        int UpdateState(PermisoModel c);

        IEnumerable<PermisoModel> GetAllActivo(PermisoModel c);


        PermisoModel GetById(PermisoModel c);
        IEnumerable<PermisoModel> GetAll(PermisoModel c);

    }
}
