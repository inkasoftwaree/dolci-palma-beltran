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
    public partial interface IUnitOfWorkParte : IUnitOfWork
    {
        int Insert(ParteEntity c);
        int Update(ParteEntity c);
        int Delete(ParteEntity c);
        ParteEntity GetById(ParteEntity c);
        IEnumerable<ParteEntity> GetAll(ParteEntity c);
    }
}