using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkEmpresa : IUnitOfWork
    {
        EmpresaEntity GetById(EmpresaEntity c);
        IEnumerable<EmpresaEntity> GetAll(EmpresaEntity c);
        ArchivoEntity GetByIdArchivo(EmpresaEntity c);


    }
}
