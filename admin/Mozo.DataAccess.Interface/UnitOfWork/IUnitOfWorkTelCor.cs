using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTelCor : IUnitOfWork
    {
        int Insert(TelCorEntity c);
        int Update(TelCorEntity c);
        int Delete(TelCorEntity c);
        IEnumerable<TelCorEntity> GetAll(TelCorEntity c);
        TelCorEntity GetById(TelCorEntity c);



    }

}
