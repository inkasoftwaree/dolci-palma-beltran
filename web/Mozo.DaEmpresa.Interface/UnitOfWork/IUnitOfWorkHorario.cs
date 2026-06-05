using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkHorario : IUnitOfWork
    {
        HorarioEntity GetById(HorarioEntity c);
        IEnumerable<HorarioEntity> GetAll(HorarioEntity c);
    }
}