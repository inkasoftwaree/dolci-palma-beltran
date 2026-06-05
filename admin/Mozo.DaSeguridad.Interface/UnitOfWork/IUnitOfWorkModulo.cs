using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkModulo : IUnitOfWork
    {
        int Insert(ModuloEntity c);
        int Update(ModuloEntity c);
        int UpdateState(ModuloEntity c);
        int Delete(ModuloEntity c);
        IEnumerable<ModuloEntity> GetAll();
        IEnumerable<ModuloEntity> GetAllActivo();
        IEnumerable<ModuloEntity> GetAllActivoSinArea();
        ModuloEntity GetById(ModuloEntity c);



    }

}
