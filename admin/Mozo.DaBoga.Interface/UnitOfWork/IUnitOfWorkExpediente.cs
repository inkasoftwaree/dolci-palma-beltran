using Mozo.Entity.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.DaBoga.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkExpediente : IUnitOfWork
    {
        int Insert(ExpedienteEntity c);
        int Update(ExpedienteEntity c);
        int UpdateState(ExpedienteEntity c);
        int UpdateResponsable(ExpedienteEntity c);
        int Delete(ExpedienteEntity c);
        ExpedienteEntity GetById(ExpedienteEntity c);
        ExpedienteEntity GetByIdHead(ExpedienteEntity c);
        IEnumerable<ExpedienteEntity> GetAll(ExpedienteEntity c);
        int GetLastExpediente(ExpedienteEntity c);


    }
}