using Mozo.Entity;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkUbigeo : IUnitOfWork
    {
        UbigeoEntity GetById(UbigeoEntity c);
        IEnumerable<UbigeoEntity> GetAllDepartamento(UbigeoEntity c);
        IEnumerable<UbigeoEntity> GetAllProvincia(UbigeoEntity c);

        IEnumerable<UbigeoEntity> GetAllDistrito(UbigeoEntity c);


    }

}
