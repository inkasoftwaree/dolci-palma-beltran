using Mozo.BlEmpresa.Model;
using System.Collections.Generic;

namespace Mozo.AppEmpresa.Interface.Service
{
    public interface ITipoService
    {

        IEnumerable<TipoModel> GetAll(TipoModel c);
        IEnumerable<TipoModel> GetAllHijo(TipoModel c);
        TipoModel GetById(TipoModel c);

        IEnumerable<TipoModel> GetAllHijoXGrupo(TipoModel c);
    }
}
