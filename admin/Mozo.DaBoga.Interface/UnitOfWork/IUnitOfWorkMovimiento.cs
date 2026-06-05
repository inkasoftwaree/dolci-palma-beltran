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
    public partial interface IUnitOfWorkMovimiento : IUnitOfWork
    {
        int Insert(MovimientoEntity c);
        int Update(MovimientoEntity c);
        int Delete(MovimientoEntity c);
        MovimientoEntity GetById(MovimientoEntity c);
        IEnumerable<MovimientoEntity> GetAll(MovimientoEntity c);
    }
}