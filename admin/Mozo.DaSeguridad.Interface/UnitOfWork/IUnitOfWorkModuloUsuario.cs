using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkModuloUsuario : IUnitOfWork
    {
        int Insert(ModuloUsuarioEntity c);
        int Update(ModuloUsuarioEntity c);
        int UpdateConfiguracion(ModuloUsuarioEntity c);
        int Delete(ModuloUsuarioEntity c);
        IEnumerable<ModuloUsuarioEntity> GetAllModulo(ModuloUsuarioEntity c);
        IEnumerable<ModuloUsuarioEntity> GetAllPersona(ModuloUsuarioEntity c);

        ModuloUsuarioEntity GetById(ModuloUsuarioEntity c);



    }

}
