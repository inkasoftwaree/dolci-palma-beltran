using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkEmpresaModulo : IUnitOfWork
    {

        int Update(EmpresaModuloEntity c);
        IEnumerable<EmpresaModuloEntity> GetAll(EmpresaModuloEntity c);

        IEnumerable<EmpresaModuloEntity> GetAllActivo(EmpresaModuloEntity c);

    }

}
