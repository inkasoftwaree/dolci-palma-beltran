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
    public partial interface IUnitOfWorkPregunta : IUnitOfWork
    {
        PreguntaEntity GetById(PreguntaEntity c);
        IEnumerable<PreguntaEntity> GetAll(PreguntaEntity c);
    }
}