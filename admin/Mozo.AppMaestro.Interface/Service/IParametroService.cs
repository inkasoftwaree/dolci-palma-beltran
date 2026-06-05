using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface IParametroService
    {
        int Update(ParametroModel c);
        IEnumerable<ParametroModel> GetAll(ParametroModel c);
        ParametroModel GetById(ParametroModel c);

    }
}
