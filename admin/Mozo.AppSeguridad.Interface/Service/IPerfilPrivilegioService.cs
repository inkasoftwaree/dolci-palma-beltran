using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IPerfilPrivilegioService
    {
        int Insert(PerfilPrivilegioModel c);
        int Delete(PerfilPrivilegioModel c);
        IEnumerable<PerfilPrivilegioModel> GetAll(PerfilPrivilegioModel c);

    }
}
