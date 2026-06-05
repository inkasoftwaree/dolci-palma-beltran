using Mozo.BlEmpresa.Model;
using System.Collections.Generic;

namespace Mozo.AppEmpresa.Interface.Service
{
    public partial interface ITelCorService
    {

        IEnumerable<TelCorModel> GetAll(TelCorModel c);

    }

}
