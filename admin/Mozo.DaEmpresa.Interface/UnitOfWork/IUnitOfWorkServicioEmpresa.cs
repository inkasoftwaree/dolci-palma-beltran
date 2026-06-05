using Mozo.Entity;
using Mozo.Entity.Empresa;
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
        int Insert(ServicioEmpresaEntity c);
        int Update(ServicioEmpresaEntity c);
        int UpdateState(ServicioEmpresaEntity c);
        int Delete(ServicioEmpresaEntity c);
        ServicioEmpresaEntity GetById(ServicioEmpresaEntity c);
        IEnumerable<ServicioEmpresaEntity> GetAll(ServicioEmpresaEntity c);

        int UpdateArchivo(ServicioEmpresaEntity c);
        ArchivoEntity GetByIdArchivo(ServicioEmpresaEntity c);
    }
}