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
    public partial interface IUnitOfWorkCliente : IUnitOfWork
    {

        ClienteEntity GetById(ClienteEntity c);
        IEnumerable<ClienteEntity> GetAll(ClienteEntity c);
        ArchivoEntity GetByIdArchivo(ClienteEntity c);
    }
}