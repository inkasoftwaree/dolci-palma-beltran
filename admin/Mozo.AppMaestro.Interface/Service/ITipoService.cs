using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface ITipoService
    {
        int Insert(TipoModel c);
        int Update(TipoModel c);
        int UpdateState(TipoModel c);
        int Delete(TipoModel c);
        IEnumerable<TipoModel> GetAll(TipoModel c);
        IEnumerable<TipoModel> GetAllActivo(TipoModel c);
        IEnumerable<TipoModel> GetAllHijoActivo(TipoModel c);
        IEnumerable<TipoModel> GetAllGrupo(TipoModel c);
        IEnumerable<TipoModel> GetAllHijo(TipoModel c);
        IEnumerable<TipoModel> GetAllHijoActivoXGrupo(TipoModel c);
        TipoModel GetById(TipoModel c);
        TipoModel GetByIdGrupo(TipoModel c);
        int UpdateDefault(TipoModel c);
        TipoModel GetPorDefecto(TipoModel c);
        IEnumerable<TipoModel> LoginGet(TipoModel c);

    }
}
