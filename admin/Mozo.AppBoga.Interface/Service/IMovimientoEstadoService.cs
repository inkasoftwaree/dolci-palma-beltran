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
    public interface IMovimientoEstadoService
    {
        int Insert(MovimientoEstadoModel c);
        int Update(MovimientoEstadoModel c);
        int Delete(MovimientoEstadoModel c);
        MovimientoEstadoModel GetById(MovimientoEstadoModel c);
        IEnumerable<MovimientoEstadoModel> GetAll(MovimientoEstadoModel c);

        MovimientoEstadoModel GetLast(MovimientoEstadoModel c);
    }
}