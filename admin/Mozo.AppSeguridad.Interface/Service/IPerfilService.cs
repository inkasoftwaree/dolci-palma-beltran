using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IPerfilService
    {
        int Insert(PerfilModel c);
        int Update(PerfilModel c);
        int UpdateState(PerfilModel c);
        int Delete(PerfilModel c);
        IEnumerable<PerfilModel> GetAll(PerfilModel c);
        IEnumerable<PerfilModel> GetAllActivo(PerfilModel c);
        PerfilModel GetById(PerfilModel c);

    }
}
