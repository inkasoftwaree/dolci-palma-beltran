using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkParametro : IUnitOfWork
    {
        int Update(ParametroEntity c);
        IEnumerable<ParametroEntity> GetAll(ParametroEntity c);
        ParametroEntity GetById(ParametroEntity c);

    }

}
