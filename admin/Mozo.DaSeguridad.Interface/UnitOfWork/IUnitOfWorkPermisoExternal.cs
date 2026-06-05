using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPermisoExternal : IUnitOfWork
    {
        int Insert(PermisoEntity Permiso, ModuloUsuarioEntity ModuloUsuario);
      

    }

}
