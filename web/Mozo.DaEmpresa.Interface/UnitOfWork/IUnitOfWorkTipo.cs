using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTipo : IUnitOfWork
    {

        IEnumerable<TipoEntity> GetAll(TipoEntity c);
        IEnumerable<TipoEntity> GetAllHijo(TipoEntity c);
        TipoEntity GetById(TipoEntity c);
        IEnumerable<TipoEntity> GetAllHijoXGrupo(TipoEntity c);

    }

}
