using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkServicioEmpresa : IUnitOfWork
    {

        ServicioEmpresaEntity GetById(ServicioEmpresaEntity c);
        IEnumerable<ServicioEmpresaEntity> GetAll(ServicioEmpresaEntity c);
        IEnumerable<ServicioEmpresaEntity> GetAllList(ServicioEmpresaEntity c);
        ArchivoEntity GetByIdArchivo(ServicioEmpresaEntity c);
    }
}