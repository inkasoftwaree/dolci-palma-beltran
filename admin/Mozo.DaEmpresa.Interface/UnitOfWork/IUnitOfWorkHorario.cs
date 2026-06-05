using Mozo.Entity.Empresa;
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
        int Insert(HorarioEntity c);
        int Update(HorarioEntity c);
        int Delete(HorarioEntity c);
        HorarioEntity GetById(HorarioEntity c);
        IEnumerable<HorarioEntity> GetAll(HorarioEntity c);
    }
}