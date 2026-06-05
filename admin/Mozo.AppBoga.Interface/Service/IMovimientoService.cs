using Mozo.Model.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.AppBoga.Interface.Service
{
    public interface IMovimientoService
    {
        int Insert(MovimientoModel c);
        int Update(MovimientoModel c);
        int Delete(MovimientoModel c);
        MovimientoModel GetById(MovimientoModel c);
        IEnumerable<MovimientoModel> GetAll(MovimientoModel c);
    }
}