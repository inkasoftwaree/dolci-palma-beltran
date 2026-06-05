using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public partial interface ITelCorService
    {
        int Insert(TelCorModel c);
        int Update(TelCorModel c);
        int Delete(TelCorModel c);
        IEnumerable<TelCorModel> GetAll(TelCorModel c);
        TelCorModel GetById(TelCorModel c);



    }

}
