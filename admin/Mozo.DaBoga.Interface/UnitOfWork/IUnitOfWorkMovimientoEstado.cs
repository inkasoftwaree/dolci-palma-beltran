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
    public partial interface IUnitOfWorkMovimientoEstado : IUnitOfWork
    {
        int Insert(MovimientoEstadoEntity c);
        int Update(MovimientoEstadoEntity c);
        int Delete(MovimientoEstadoEntity c);
        MovimientoEstadoEntity GetById(MovimientoEstadoEntity c);
        IEnumerable<MovimientoEstadoEntity> GetAll(MovimientoEstadoEntity c);

        MovimientoEstadoEntity GetLast(MovimientoEstadoEntity c);
    }
}