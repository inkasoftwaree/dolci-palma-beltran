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
    public partial interface IUnitOfWorkCliente : IUnitOfWork
    {
        int Insert(ClienteEntity c);
        int Update(ClienteEntity c);
        int UpdateState(ClienteEntity c);
        int Delete(ClienteEntity c);
        ClienteEntity GetById(ClienteEntity c);
        IEnumerable<ClienteEntity> GetAll(ClienteEntity c);


        int UpdateArchivo(ClienteEntity c);
        ArchivoEntity GetByIdArchivo(ClienteEntity c);
    }
}