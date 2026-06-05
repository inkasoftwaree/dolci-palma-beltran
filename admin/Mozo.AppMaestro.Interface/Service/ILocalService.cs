using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface ILocalService
    {
        int Insert(LocalModel c);
        int Update(LocalModel c);
        int UpdateState(LocalModel c);
        int Delete(LocalModel c);
        IEnumerable<LocalModel> GetAll(LocalModel c);
        IEnumerable<LocalModel> GetAllActivo(LocalModel c);
        LocalModel GetById(LocalModel c);

    }
}
