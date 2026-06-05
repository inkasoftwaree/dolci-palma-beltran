using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTipo : IUnitOfWork
    {
        int Insert(TipoEntity c);
        int Update(TipoEntity c);
        int UpdateState(TipoEntity c);
        int Delete(TipoEntity c);
        IEnumerable<TipoEntity> GetAll(TipoEntity c);
        IEnumerable<TipoEntity> GetAllHijo(TipoEntity c);
        IEnumerable<TipoEntity> GetAllGrupo(TipoEntity c);
        TipoEntity GetById(TipoEntity c);
        TipoEntity GetByIdGrupo(TipoEntity c);
        IEnumerable<TipoEntity> GetAllActivo(TipoEntity c);
        IEnumerable<TipoEntity> GetAllHijoActivo(TipoEntity c);

        IEnumerable<TipoEntity> GetAllHijoActivoXGrupo(TipoEntity c);


        int UpdateDefault(TipoEntity c);
        TipoEntity GetPorDefecto(TipoEntity c);
        IEnumerable<TipoEntity> LoginGet(TipoEntity c);

    }

}
