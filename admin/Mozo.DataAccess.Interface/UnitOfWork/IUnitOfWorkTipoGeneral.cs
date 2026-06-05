using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTipoGeneral : IUnitOfWork
    {


        TipoGeneralEntity GetById(TipoGeneralEntity c);
        TipoGeneralEntity GetByIdModulo(TipoGeneralEntity c);
        IEnumerable<TipoGeneralEntity> GetAllActivo(TipoGeneralEntity c);
        IEnumerable<TipoGeneralEntity> GetAllActivoByModulo(TipoGeneralEntity c);

    }

}
