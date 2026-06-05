using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPerfil : IUnitOfWork
    {
        int Insert(PerfilEntity c);
        int Update(PerfilEntity c);
        int UpdateState(PerfilEntity c);
        int Delete(PerfilEntity c);
        IEnumerable<PerfilEntity> GetAll(PerfilEntity c);
        IEnumerable<PerfilEntity> GetAllActivo(PerfilEntity c);
        PerfilEntity GetById(PerfilEntity c);



    }

}
