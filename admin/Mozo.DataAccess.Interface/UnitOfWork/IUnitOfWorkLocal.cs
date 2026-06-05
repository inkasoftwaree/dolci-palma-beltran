using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkLocal : IUnitOfWork
    {
        int Insert(LocalEntity c);
        int Update(LocalEntity c);
        int UpdateState(LocalEntity c);
        int Delete(LocalEntity c);
        IEnumerable<LocalEntity> GetAll(LocalEntity c);
        IEnumerable<LocalEntity> GetAllActivo(LocalEntity c);
        LocalEntity GetById(LocalEntity c);



    }

}
