using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface ITipoGeneralService
    {
        TipoGeneralModel GetById(TipoGeneralModel c);
        TipoGeneralModel GetByIdModulo(TipoGeneralModel c);
        IEnumerable<TipoGeneralModel> GetAllActivo(TipoGeneralModel c);
        IEnumerable<TipoGeneralModel> GetAllActivoByModulo(TipoGeneralModel c);

        //IEnumerable<TipoGeneralModel> GetAllTipoPersonaActivo(TipoGeneralModel c);

    }
}
